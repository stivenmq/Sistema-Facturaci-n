using System.Data.SqlClient;

namespace Pantallas_Sistema_facturacion.CapaDatos
{
    public class Conexion
    {
        private SqlConnection conexion = new SqlConnection(
            @"Server=.\SQLEXPRESS;Database=SistemaFacturacion;Integrated Security=true");

        public SqlConnection AbrirConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();
            return conexion;
        }

        public SqlConnection CerrarConexion()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
            return conexion;
        }
    }
}