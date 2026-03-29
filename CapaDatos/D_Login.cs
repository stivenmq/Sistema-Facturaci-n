using System.Data.SqlClient;
using Pantallas_Sistema_facturacion.CapaEntidad;

namespace Pantallas_Sistema_facturacion.CapaDatos
{
    public class D_Login
    {
        Conexion conexion = new Conexion();

        public bool ValidarUsuario(E_Usuario usuario)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM TBLSEGURIDAD WHERE Usuario=@usuario AND Password=@password",
                conexion.AbrirConexion());

            cmd.Parameters.AddWithValue("@usuario", usuario.Usuario);
            cmd.Parameters.AddWithValue("@password", usuario.Password);

            int resultado = (int)cmd.ExecuteScalar();

            conexion.CerrarConexion();

            return resultado > 0;
        }
    }
}