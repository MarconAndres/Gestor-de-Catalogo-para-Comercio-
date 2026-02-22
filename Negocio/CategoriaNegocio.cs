using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace Negocio
{
    public class CategoriaNegocio
    {

        public List<Categoria> List() 
        { 
            List<Categoria> lista = new List<Categoria>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearquery("select Id, Descripcion from CATEGORIAS");
                datos.ejecutarlectura();

                while (datos.Lector.Read())
                {
                    Categoria aux = new Categoria();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Descripcion = (string)datos.Lector ["Descripcion"];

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
