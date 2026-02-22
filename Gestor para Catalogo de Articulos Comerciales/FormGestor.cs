using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using Negocio;
using DataAccess;

namespace Gestor_para_Catalogo_de_Articulos_Comerciales
{
    public partial class Form1 : Form
    {

        private List<Articulo> ListaArticulos;
        public Form1()
        {
            InitializeComponent();
        }

        private void cargar()
        {
            ArticuloNegocio articuloNegocio = new ArticuloNegocio();

            try
            {
                ListaArticulos = articuloNegocio.listar();
                dgvArticulos.DataSource = ListaArticulos;
                ocultarcolumnas();
                cargarimagen(ListaArticulos[0].ImagenUrl);
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.ToString());
            }
        }
        private void ocultarcolumnas()
        {
            dgvArticulos.Columns["ID"].Visible = false;
            dgvArticulos.Columns["ImagenUrl"].Visible = false;
        }
        private void cargarimagen(string imagen)
        {
            try
            {
                PboxArticulo.Load(imagen);
            }
            catch (Exception)
            {

                PboxArticulo.Load("https://media.istockphoto.com/id/1147544807/vector/thumbnail-image-vector-graphic.jpg?s=612x612&w=0&k=20&c=rnCKVbdxqkjlcs3xH87-9gocETqpspHFXu5dIGB4wuM=");
            }
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            cargar();
            comboBoxCampo.Items.Add("Codigo");
            comboBoxCampo.Items.Add("Precio");
            comboBoxCampo.Items.Add("Marca");
            comboBoxCampo.Items.Add("Categoria");
        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow != null)
            {
                Articulo selecionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                cargarimagen(selecionado.ImagenUrl);
            }
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            frmAltaArticulo agregararticulo = new frmAltaArticulo();
            agregararticulo.ShowDialog();
            cargar();
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            Articulo seleccionado;
            seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;

            frmAltaArticulo mofificar = new frmAltaArticulo(seleccionado, false);
            mofificar.ShowDialog();
            cargar();
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            Articulo seleccionado;
            try
            {
                DialogResult respuesta = MessageBox.Show("Quieres Eliminar?", "Eliminando", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (respuesta == DialogResult.Yes)
                {
                    seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                    negocio.eliminar(seleccionado.Id);
                    cargar();
                }
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.ToString());
            }
        }

        
        private void dgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            frmAltaArticulo detalle = new frmAltaArticulo(seleccionado, true);
            detalle.ShowDialog();
            cargar();
        }

        private void buttonDetalle_Click(object sender, EventArgs e)
        {
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            frmAltaArticulo detalle = new frmAltaArticulo(seleccionado, true);
            detalle.ShowDialog();
            cargar();
        }

        private void textBoxfiltroRapido_TextChanged(object sender, EventArgs e)
        {
            List<Articulo> listafiltrada;
            string filtro = textBoxfiltroRapido.Text;

            if (filtro != "")
            {
                listafiltrada = ListaArticulos.FindAll(x => x.Nombre.ToUpper().Contains(filtro.ToUpper()) || x.marca.Descripcion.ToUpper().Contains(filtro.ToUpper()));
            }
            else
            {
                listafiltrada = ListaArticulos;
            }

            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = listafiltrada;
            ocultarcolumnas();
        }

        private bool validarfiltro()
        {
            if (comboBoxCampo.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor ingrese un Campo.");
                return false;
            }
            if (comboBoxCriterio.SelectedIndex < 0)
            {
                MessageBox.Show("Por favor ingrese un criterio.");
                return false;
            }
            if (comboBoxCampo.SelectedIndex.ToString() == "Precio")
            {
                if (!(solonumeros(textBoxFiltroAv.Text)))
                {
                    MessageBox.Show("Por favor, ingrese solmente numeros");
                    return false;
                }
            }
            return true;
        }

        private bool solonumeros(string cadena)
        {
            foreach (char caracter in cadena)
            {
                if (!(char.IsNumber(caracter)))
                {
                    return false;
                }
            }
            return true;
        }

        private void comboBoxCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = comboBoxCampo.SelectedItem.ToString();

            if (opcion == "Precio")
            {
                comboBoxCriterio.Items.Clear();
                comboBoxCriterio.Items.Add("Mayor a");
                comboBoxCriterio.Items.Add("Menor a");
                comboBoxCriterio.Items.Add("igual a");
            }else if (opcion == "Codigo")
            {
                comboBoxCriterio.Items.Clear();
                comboBoxCriterio.Items.Add("Comienza con");
                comboBoxCriterio.Items.Add("Termina con");
                comboBoxCriterio.Items.Add("Contiene");
            }
            else
            {
                comboBoxCriterio.Items.Clear();
                comboBoxCriterio.Items.Add("Comienza con");
                comboBoxCriterio.Items.Add("Termina con");
                comboBoxCriterio.Items.Add("Contiene");
            }
        }

        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            try
            {
                string campo = comboBoxCampo.SelectedItem.ToString();
                string criterio = comboBoxCriterio.SelectedItem.ToString();
                string filtro = textBoxFiltroAv.Text;
                dgvArticulos.DataSource = negocio.filtrar(campo, criterio, filtro);
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.ToString());
            }
        }
    }
}




