using Pantallas_Sistema_facturacion.CapaDatos;
using Pantallas_Sistema_facturacion.CapaDatos;
using Pantallas_Sistema_facturacion.CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;


namespace Pantallas_Sistema_facturacion.CapaNegocio
{
    public class N_Clientes
    {
        private AccesoDatos accesoDatos = new AccesoDatos();

        public List<Cliente> ListarClientes()
        {
            var lista = new List<Cliente>();
            DataTable dt = accesoDatos.EjecutarConsulta("SELECT * FROM Clientes");

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(new Cliente
                {
                    Id = Convert.ToInt32(fila["Id"]),
                    Nombre = fila["Nombre"].ToString(),
                    Documento = fila["Documento"].ToString(),
                    Direccion = fila["Direccion"].ToString(),
                    Telefono = fila["Telefono"].ToString(),
                    Email = fila["Email"].ToString()
                });
            }
            return lista;
        }

        public void InsertarCliente(Cliente c)
        {
            string comando = $@"
                INSERT INTO Clientes (Nombre, Documento, Direccion, Telefono, Email)
                VALUES (
                    '{c.Nombre.Replace("'", "''")}',
                    '{c.Documento.Replace("'", "''")}',
                    '{c.Direccion.Replace("'", "''")}',
                    '{c.Telefono.Replace("'", "''")}',
                    '{c.Email.Replace("'", "''")}'
                )";

            accesoDatos.EjecutarComando(comando);
        }

        public void ActualizarCliente(Cliente c)
        {
            string comando = $@"
                UPDATE Clientes
                SET Nombre = '{c.Nombre.Replace("'", "''")}',
                    Documento = '{c.Documento.Replace("'", "''")}',
                    Direccion = '{c.Direccion.Replace("'", "''")}',
                    Telefono = '{c.Telefono.Replace("'", "''")}',
                    Email = '{c.Email.Replace("'", "''")}'
                WHERE Id = {c.Id}";

            accesoDatos.EjecutarComando(comando);
        }

        public void EliminarCliente(int id)
        {
            accesoDatos.EjecutarComando($"DELETE FROM Clientes WHERE Id = {id}");
        }
    }
}