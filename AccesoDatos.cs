using System;
using System;
using System.Data;
using System.Data.SqlClient;


namespace Pantallas_Sistema_facturacion
{
    internal class AccesoDatos
    {
        private string cadenaConexion;

        public AccesoDatos()
        {
            
            cadenaConexion = @"Server=.\SQLEXPRESS;Database=SistemaFacturacion;Trusted_Connection=True;";
        }

        // Método para consultas SELECT
        public DataTable EjecutarConsulta(string consulta)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Método para INSERT, UPDATE, DELETE
        public int EjecutarComando(string comando)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                conexion.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conexion))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
