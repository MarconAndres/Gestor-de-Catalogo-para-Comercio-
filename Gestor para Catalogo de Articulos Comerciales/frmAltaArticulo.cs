using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestor_para_Catalogo_de_Articulos_Comerciales
{
    public partial class frmAltaArticulo : Form
    {
        private Articulo articulo = null;
        private bool mododetalle = false;
       
        
        public frmAltaArticulo()
        {
            InitializeComponent();
        }
     
        public frmAltaArticulo (Articulo seleccionado, bool detalle)
        {
            InitializeComponent();
            this.articulo = seleccionado;
            this.mododetalle = detalle;
            
        }
        private void frmAltaArticulo_Load(object sender, EventArgs e)
        {
            CategoriaNegocio categoria = new CategoriaNegocio();
            MarcaNegocio marca = new MarcaNegocio();

            try
            {
                comboBoxCategoria.DataSource = categoria.List();
                comboBoxCategoria.ValueMember = "Id";
                comboBoxCategoria.DisplayMember = "Descripcion";

                comboBoxMarca.DataSource = marca.list();
                comboBoxMarca.ValueMember = "Id";
                comboBoxMarca.DisplayMember = "Descripcion";

                if (articulo != null)
                {
                    textBoxCodigo.Text = articulo.Codigo;
                    textBoxNombre.Text = articulo.Nombre;
                    textBoxDescripcion.Text = articulo.Descripcion;
                    textBoxImagenUrl.Text = articulo.ImagenUrl;
                    cargarimagen(articulo.ImagenUrl);             
                    numericUpDownPrecio.Value = articulo.Precio;
                    comboBoxMarca.SelectedItem = articulo.marca;
                    comboBoxCategoria.SelectedItem = articulo.categoria;
                    comboBoxMarca.SelectedValue = articulo.marca.Id;
                    comboBoxCategoria.SelectedValue = articulo.categoria.Id;
                }
                if (mododetalle)
                {
                    Text = "Detalle del Articulo";
                    bloquearcontroles();
                }
                else
                {
                    Text = "Modificar Articulo";
                }
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.ToString());
            }
        }

        private void bloquearcontroles()
        {
            textBoxCodigo.ReadOnly = true;
            textBoxNombre.ReadOnly = true;
            comboBoxMarca.Enabled = false;
            comboBoxCategoria.Enabled = false;
            numericUpDownPrecio.ReadOnly = true;
            buttonAceptar.Visible = false;
        }

        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();

            try
            {
                if (articulo == null)
                    articulo = new Articulo();

                articulo.Codigo = textBoxCodigo.Text;
                articulo.Nombre = textBoxNombre.Text;
                articulo.Descripcion = textBoxDescripcion.Text;
                articulo.ImagenUrl = textBoxImagenUrl.Text;
                articulo.Precio = numericUpDownPrecio.Value;
                articulo.marca = (Marca)comboBoxMarca.SelectedItem;
                articulo.categoria = (Categoria)comboBoxCategoria.SelectedItem;

                if (articulo.Id != 0)
                {
                    negocio.modificar(articulo);
                    MessageBox.Show("Modificado exitosamente");
                }
                else
                {
                    negocio.agregar(articulo);
                    MessageBox.Show("Agregado exitosamente");
                }
                Close();
            }
            catch (Exception Ex)
            {

                MessageBox.Show(Ex.ToString());
            }
        }

        private void cargarimagen (string imagen)
        {
            try
            {
                pictureBoxAltaArticulo.Load(imagen);
            }
            catch (Exception Ex)
            {

                pictureBoxAltaArticulo.Load("https://media.istockphoto.com/id/1147544807/vector/thumbnail-image-vector-graphic.jpg?s=612x612&w=0&k=20&c=rnCKVbdxqkjlcs3xH87-9gocETqpspHFXu5dIGB4wuM=");
            }
        }

        private void textBoxImagenUrl_Leave(object sender, EventArgs e)
        {
            cargarimagen(textBoxImagenUrl.Text);
        }

        private void pictureBoxAltaArticulo_Click(object sender, EventArgs e)
        {

        }
    }
}
