using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmFacturas : Form
    {
        public string NroFactura { get; set; }
        public string Cliente { get; set; }
        public string Empleado { get; set; }
        public decimal Descuento { get; set; }
        public decimal TotalFactura { get; set; }
        public string DetallesFactura { get; set; }
        public DateTime Fecha { get; set; }
        public string Mes { get; set; }
        public string EstadoFactura { get; set; }

        public frmFacturas()
        {
            InitializeComponent();
            CargarCombos();
        }

        private void CargarCombos()
        {
            cmbCliente.Items.AddRange(new string[] { "Juan Pérez", "Carlos Ruiz" });
            cmbEmpleado.Items.AddRange(new string[] { "Ana López", "Mario Díaz" });
            cmbEstado.Items.AddRange(new string[] { "Pagada", "Pendiente", "Anulada" });
            cmbMes.Items.AddRange(System.Globalization.DateTimeFormatInfo.CurrentInfo.MonthNames);
        }

        public void CargarDatos()
        {
            txtNroFactura.Text = NroFactura;
            cmbCliente.SelectedItem = Cliente;
            cmbEmpleado.SelectedItem = Empleado;
            txtDescuento.Text = Descuento.ToString("F2");
            txtTotal.Text = TotalFactura.ToString("F2");
            txtDetalles.Text = DetallesFactura;
            dtpFecha.Value = Fecha == DateTime.MinValue ? DateTime.Now : Fecha;
            cmbMes.SelectedItem = Mes;
            cmbEstado.SelectedItem = EstadoFactura;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Validar Nro Factura
            if (string.IsNullOrWhiteSpace(txtNroFactura.Text))
            {
                MessageBox.Show("Ingrese el Número de Factura.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNroFactura.Focus();
                return;
            }

            // Validar Cliente
            if (cmbCliente.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Cliente.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCliente.Focus();
                return;
            }

            // Validar Empleado
            if (cmbEmpleado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Empleado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbEmpleado.Focus();
                return;
            }

            // Validar Descuento
            if (!decimal.TryParse(txtDescuento.Text.Trim(), out decimal descuento))
            {
                MessageBox.Show("Ingrese un Descuento válido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDescuento.Focus();
                return;
            }

            // Validar Total
            if (!decimal.TryParse(txtTotal.Text.Trim(), out decimal total))
            {
                MessageBox.Show("Ingrese un Total válido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTotal.Focus();
                return;
            }

            // Validar Detalles
            if (string.IsNullOrWhiteSpace(txtDetalles.Text))
            {
                MessageBox.Show("Ingrese los Detalles de la Factura.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDetalles.Focus();
                return;
            }

            // Validar Mes
            if (cmbMes.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el Mes.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbMes.Focus();
                return;
            }

            // Validar Estado
            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el Estado de la Factura.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbEstado.Focus();
                return;
            }

            // Si todo está correcto → asignamos propiedades
            NroFactura = txtNroFactura.Text.Trim();
            Cliente = cmbCliente.SelectedItem.ToString();
            Empleado = cmbEmpleado.SelectedItem.ToString();
            Descuento = descuento;
            TotalFactura = total;
            DetallesFactura = txtDetalles.Text.Trim();
            Fecha = dtpFecha.Value;
            Mes = cmbMes.SelectedItem.ToString();
            EstadoFactura = cmbEstado.SelectedItem.ToString();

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