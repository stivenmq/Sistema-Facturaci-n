using System;

namespace Pantallas_Sistema_facturacion.CapaEntidad
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Documento { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaRetiro { get; set; }
        public string DatosAdicionales { get; set; }
    }
}