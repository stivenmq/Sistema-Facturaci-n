using System;
using System.Collections.Generic;
using Pantallas_Sistema_facturacion.CapaEntidad;
using Pantallas_Sistema_facturacion.CapaDatos; // Aquí usarás tu clase AccesoDatos para SQL

namespace Pantallas_Sistema_facturacion.CapaNegocio
{
    public class N_Productos
    {
        private AccesoDatos datos = new AccesoDatos(); // Reutilizamos tu capa de acceso a BD

        public List<Producto> ListarProductos()
        {
            List<Producto> lista = new List<Producto>();
            try
            {
                string consulta = "SELECT Id, Nombre, Codigo, PrecioCompra, PrecioVenta, Cantidad, Categoria FROM Productos";
                var dt = datos.EjecutarConsulta(consulta);
                foreach (System.Data.DataRow fila in dt.Rows)
                {
                    lista.Add(new Producto
                    {
                        Id = Convert.ToInt32(fila["Id"]),
                        Nombre = fila["Nombre"].ToString(),
                        Codigo = fila["Codigo"].ToString(),
                        PrecioCompra = Convert.ToDecimal(fila["PrecioCompra"]),
                        PrecioVenta = Convert.ToDecimal(fila["PrecioVenta"]),
                        Cantidad = Convert.ToInt32(fila["Cantidad"]),
                        Categoria = fila["Categoria"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar productos: " + ex.Message);
            }
            return lista;
        }

        public void InsertarProducto(Producto producto)
        {
            string comando = $@"
                INSERT INTO Productos (Nombre, Codigo, PrecioCompra, PrecioVenta, Cantidad, Categoria)
                VALUES (
                    '{producto.Nombre.Replace("'", "''")}',
                    '{producto.Codigo.Replace("'", "''")}',
                    {producto.PrecioCompra},
                    {producto.PrecioVenta},
                    {producto.Cantidad},
                    '{producto.Categoria.Replace("'", "''")}'
                )";
            datos.EjecutarComando(comando);
        }

        public void ActualizarProducto(Producto producto)
        {
            string comando = $@"
                UPDATE Productos
                SET Nombre = '{producto.Nombre.Replace("'", "''")}',
                    Codigo = '{producto.Codigo.Replace("'", "''")}',
                    PrecioCompra = {producto.PrecioCompra},
                    PrecioVenta = {producto.PrecioVenta},
                    Cantidad = {producto.Cantidad},
                    Categoria = '{producto.Categoria.Replace("'", "''")}'
                WHERE Id = {producto.Id}";
            datos.EjecutarComando(comando);
        }

        public void EliminarProducto(int id)
        {
            string comando = $"DELETE FROM Productos WHERE Id = {id}";
            datos.EjecutarComando(comando);
        }
    }
}