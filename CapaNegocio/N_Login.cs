using Pantallas_Sistema_facturacion.CapaDatos;
using Pantallas_Sistema_facturacion.CapaEntidad;

namespace Pantallas_Sistema_facturacion.CapaNegocio
{
    public class N_Login
    {
        D_Login datos = new D_Login();

        public bool ValidarUsuario(string usuario, string password)
        {
            E_Usuario obj = new E_Usuario();
            obj.Usuario = usuario;
            obj.Password = password;

            return datos.ValidarUsuario(obj);
        }
    }
}