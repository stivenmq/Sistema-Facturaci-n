using System;
using System.Windows.Forms;
using Pantallas_Sistema_facturacion.CapaEntidad;
using Pantallas_Sistema_facturacion.CapaNegocio;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    public partial class frmProductos : Form
    {
        // Propiedades para pasar datos al frmLista_Productos o a la capa negocio
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Cantidad { get; set; }
        public string Categoria { get; set; }

        public frmProductos()
        {
            InitializeComponent();
            CargarCategorias();
        }

        // Carga los valores en los controles desde las propiedades
        public void CargarDatos()
        {
            txtNombre.Text = Nombre;
            txtCodigo.Text = Codigo;
            txtPrecioCompra.Text = PrecioCompra.ToString("F2");
            txtPrecioVenta.Text = PrecioVenta.ToString("F2");
            txtCantidad.Text = Cantidad.ToString();
            cmbCategoria.SelectedItem = Categoria;
        }

        private void CargarCategorias()
        {
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Electrónica");
            cmbCategoria.Items.Add("Alimentos");
            cmbCategoria.Items.Add("Ropa");
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Nombre = txtNombre.Text.Trim();
            Codigo = txtCodigo.Text.Trim();
            Categoria = cmbCategoria.SelectedItem?.ToString(); // evita null

            // Validaciones
            if (!decimal.TryParse(txtPrecioCompra.Text.Trim(), out decimal precioCompra))
            {
                MessageBox.Show("Ingrese un Precio de Compra válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrecioCompra.Focus();
                return;
            }
            PrecioCompra = precioCompra;

            if (!decimal.TryParse(txtPrecioVenta.Text.Trim(), out decimal precioVenta))
            {
                MessageBox.Show("Ingrese un Precio de Venta válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrecioVenta.Focus();
                return;
            }
            PrecioVenta = precioVenta;

            if (!int.TryParse(txtCantidad.Text.Trim(), out int cantidad))
            {
                MessageBox.Show("Ingrese una Cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCantidad.Focus();
                return;
            }
            Cantidad = cantidad;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}