using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using Dominio;

namespace Negocio
{
    public class MarcaNegocio
    {
        public List<Marca> list()
        {
            List<Marca> lista = new List<Marca>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearquery("select Id, descripcion from MARCAS");
                datos.ejecutarlectura();

                while (datos.Lector.Read())
                {
                    Marca aux = new Marca();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];

                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
            finally { datos.cerrarconexion(); }
        }
    }
}
