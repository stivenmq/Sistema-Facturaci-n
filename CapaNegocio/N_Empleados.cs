using Pantallas_Sistema_facturacion.CapaDatos;
using Pantallas_Sistema_facturacion.CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data;

namespace Pantallas_Sistema_facturacion.CapaNegocio
{
    public class N_Empleados
    {
        private AccesoDatos accesoDatos = new AccesoDatos();

        public List<Empleado> ListarEmpleados()
        {
            var lista = new List<Empleado>();
            DataTable dt = accesoDatos.EjecutarConsulta("SELECT * FROM Empleados");

            foreach (DataRow fila in dt.Rows)
            {
                lista.Add(new Empleado
                {
                    Id = Convert.ToInt32(fila["Id"]),
                    Nombre = fila["Nombre"].ToString(),
                    Documento = fila["Documento"].ToString(),
                    Direccion = fila["Direccion"].ToString(),
                    Telefono = fila["Telefono"].ToString(),
                    Email = fila["Email"].ToString(),
                    Rol = fila["Rol"].ToString(),
                    FechaIngreso = Convert.ToDateTime(fila["FechaIngreso"]),
                    FechaRetiro = string.IsNullOrEmpty(fila["FechaRetiro"].ToString()) ? null : (DateTime?)Convert.ToDateTime(fila["FechaRetiro"]),
                    DatosAdicionales = fila["DatosAdicionales"].ToString()
                });
            }
            return lista;
        }

        public void InsertarEmpleado(Empleado emp)
        {
            string comando = $@"
                INSERT INTO Empleados (Nombre, Documento, Direccion, Telefono, Email, Rol, FechaIngreso, FechaRetiro, DatosAdicionales)
                VALUES (
                    '{emp.Nombre.Replace("'", "''")}',
                    '{emp.Documento.Replace("'", "''")}',
                    '{emp.Direccion.Replace("'", "''")}',
                    '{emp.Telefono.Replace("'", "''")}',
                    '{emp.Email.Replace("'", "''")}',
                    '{emp.Rol.Replace("'", "''")}',
                    '{emp.FechaIngreso:yyyy-MM-dd}',
                    {(emp.FechaRetiro.HasValue ? $"'{emp.FechaRetiro:yyyy-MM-dd}'" : "NULL")},
                    '{emp.DatosAdicionales.Replace("'", "''")}'
                )";
            accesoDatos.EjecutarComando(comando);
        }

        public void ActualizarEmpleado(Empleado emp)
        {
            string comando = $@"
                UPDATE Empleados
                SET Nombre = '{emp.Nombre.Replace("'", "''")}',
                    Documento = '{emp.Documento.Replace("'", "''")}',
                    Direccion = '{emp.Direccion.Replace("'", "''")}',
                    Telefono = '{emp.Telefono.Replace("'", "''")}',
                    Email = '{emp.Email.Replace("'", "''")}',
                    Rol = '{emp.Rol.Replace("'", "''")}',
                    FechaIngreso = '{emp.FechaIngreso:yyyy-MM-dd}',
                    FechaRetiro = {(emp.FechaRetiro.HasValue ? $"'{emp.FechaRetiro:yyyy-MM-dd}'" : "NULL")},
                    DatosAdicionales = '{emp.DatosAdicionales.Replace("'", "''")}'
                WHERE Id = {emp.Id}";
            accesoDatos.EjecutarComando(comando);
        }

        public void EliminarEmpleado(int id)
        {
            accesoDatos.EjecutarComando($"DELETE FROM Empleados WHERE Id = {id}");
        }
    }
}