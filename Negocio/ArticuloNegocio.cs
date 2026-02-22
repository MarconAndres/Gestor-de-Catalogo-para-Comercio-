using DataAccess;
using Dominio;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ArticuloNegocio
    {
        public List<Articulo> listar()
        {
            List<Articulo> lista = new List<Articulo>();
            SqlConnection conexion = new SqlConnection();
            SqlCommand comando = new SqlCommand();
            SqlDataReader reader;

            try
            {
                conexion.ConnectionString = "server=.\\SQLEXPRESS;Database=CATALOGO_DB; Integrated Security=True;";
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = "SELECT A.Id, A.Codigo, A.Nombre, A.Descripcion, A.ImagenUrl, A.Precio, M.Descripcion as Marca, C.Descripcion as Categoria, A.IdMarca, A.IdCategoria FROM ARTICULOS A LEFT JOIN MARCAS M ON A.IdMarca = M.Id LEFT JOIN CATEGORIAS C ON A.IdCategoria = C.Id";
                comando.Connection = conexion;

                conexion.Open();
                reader = comando.ExecuteReader();

                while (reader.Read()) 
                { 
                    Articulo aux = new Articulo();
                    aux.Id = (int)reader["Id"];
                    aux.Codigo = (string)reader["Codigo"];
                    aux.Nombre = (string)reader["Nombre"];
                    aux.Descripcion = (string)reader["Descripcion"];

                    if (!(reader.IsDBNull(reader.GetOrdinal("ImagenUrl"))))
                        aux.ImagenUrl = (string)reader["ImagenUrl"];

                    aux.Precio = (decimal)reader["Precio"];
                    aux.marca = new Marca ();  
                    aux.marca.Id = (int)reader["IdMarca"];
                    aux.marca.Descripcion = (string)reader["Marca"];
                    aux.categoria = new Categoria ();
                    aux.categoria.Id = (int)(reader["IdCategoria"]);
                    aux.categoria.Descripcion = (string)reader["Categoria"];



                    lista.Add(aux);
                }
                conexion.Close();
                return lista;
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
            finally { conexion.Close(); }
        }

        public void agregar (Articulo nuevo)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearquery("INSERT INTO ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio) " + "VALUES (@codigo, @nombre, @desc, @idMarca, @idCategoria, @img, @precio)");
                datos.setearparametros("@codigo", nuevo.Codigo);
                datos.setearparametros("@nombre", nuevo.Nombre);
                datos.setearparametros("@desc", nuevo.Descripcion);
                datos.setearparametros("@idMarca", nuevo.marca.Id);
                datos.setearparametros("@idCategoria", nuevo.categoria.Id);
                datos.setearparametros("@img", nuevo.ImagenUrl);
                datos.setearparametros("@precio", nuevo.Precio);
                datos.ejecutarAccion();
            }

            catch (Exception Ex)
            {

                throw Ex;
            }
            finally { datos.cerrarconexion(); }
        }

        public void modificar (Articulo articulo)
        {
            AccesoDatos datos = new AccesoDatos ();

            try
            {
                datos.setearquery("UPDATE ARTICULOS SET Codigo = @codigo, Nombre = @nombre, Descripcion = @desc, " + "IdMarca = @idMarca, IdCategoria = @idCategoria, ImagenUrl = @img, Precio = @precio " + "WHERE Id = @id");
                datos.setearparametros("@codigo", articulo.Codigo);
                datos.setearparametros("@nombre", articulo.Nombre);
                datos.setearparametros("@desc", articulo.Descripcion);
                datos.setearparametros("@idMarca", articulo.marca.Id);
                datos.setearparametros("@idCategoria", articulo.categoria.Id);
                datos.setearparametros("@img", articulo.ImagenUrl);
                datos.setearparametros("@precio", articulo.Precio);
                datos.setearparametros("@id", articulo.Id);
                datos.ejecutarAccion();
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
            finally { datos.cerrarconexion(); }
        } 
        
        public void eliminar (int Id)
        {
            try
            {
                AccesoDatos datos = new AccesoDatos();
                datos.setearquery("DELETE FROM ARTICULOS WHERE Id = @id");
                datos.setearparametros("@ID", Id);
                datos.ejecutarAccion();
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }

        public List<Articulo> filtrar(string campo, string criterio, string filtro)
        {
            List<Articulo> lista = new List<Articulo>();
            AccesoDatos datos = new AccesoDatos ();
            try
            {
                string consulta = "SELECT A.Id, A.Codigo, A.Nombre, A.Descripcion, A.ImagenUrl, A.Precio, M.Descripcion as Marca, C.Descripcion as Categoria, A.IdMarca, A.IdCategoria FROM ARTICULOS A LEFT JOIN MARCAS M ON A.IdMarca = M.Id LEFT JOIN CATEGORIAS C ON A.IdCategoria = C.Id where ";
                if (campo == "Precio")
                {
                    switch (criterio)
                    {
                        case "Mayor a":
                            consulta += "Precio > " + filtro;
                            break;
                        case "Menor a":
                            consulta += "Precio < " + filtro;
                            break;
                        default:
                            consulta += "Precio = " + filtro;
                            break;
                    }
                }else if (campo == "Codigo")
                {
                    switch (criterio)
                    {
                        case "Comienza con":
                            consulta += "Codigo like '" + filtro + "%'";
                            break;
                        case "Termina con":
                            consulta += "Codigo Like '%" + filtro + "'";
                            break;
                        default:
                            consulta += "Codigo like '%" + filtro + "%'";
                            break;
                    }
                }
                else if (campo == "Marca")
                {
                    switch (criterio)
                    {
                        case "Comienza con":
                            consulta += "M.Descripcion like '" + filtro + "%'";
                            break;
                        case "Termina con":
                            consulta += "M.Descripcion Like '%" + filtro + "'";
                            break;
                        default:
                            consulta += "M.Descripcion like '%" + filtro + "%'";
                            break;
                    }
                }
                else
                {
                    switch (criterio)
                    {
                        case "Comienza con":
                            consulta += "C.Descripcion like '" + filtro + "%'";
                            break;
                        case "Termina con":
                            consulta += "C.Descripcion Like '%" + filtro + "'";
                            break;
                        default:
                            consulta += "C.Descripcion like '%" + filtro + "%'";
                            break;
                    }
                }



                    datos.setearquery(consulta);
                datos.ejecutarlectura();
                while (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Codigo = (string)datos.Lector["Codigo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];

                    if (!(datos.Lector.IsDBNull(datos.Lector.GetOrdinal("ImagenUrl"))))
                        aux.ImagenUrl = (string)datos.Lector["ImagenUrl"];

                    aux.Precio = (decimal)datos.Lector["Precio"];
                    aux.marca = new Marca();
                    aux.marca.Id = (int)datos.Lector["IdMarca"];
                    aux.marca.Descripcion = (string)datos.Lector["Marca"];
                    aux.categoria = new Categoria();
                    aux.categoria.Id = (int)(datos.Lector["IdCategoria"]);
                    aux.categoria.Descripcion = (string)datos.Lector["Categoria"];



                    lista.Add(aux);
                }



                return lista;            
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
        }
    }
}
