using System;

namespace Pantallas_Sistema_facturacion.CapaEntidad
{
    public class Producto
    {
        public int Id { get; set; }             // Identificador único en la base de datos
        public string Nombre { get; set; }      // Nombre del producto
        public string Codigo { get; set; }      // Código interno o SKU
        public decimal PrecioCompra { get; set; } // Precio de compra
        public decimal PrecioVenta { get; set; }  // Precio de venta
        public int Cantidad { get; set; }       // Stock disponible
        public string Categoria { get; set; }   // Categoría del producto
    }
}