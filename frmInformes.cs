using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmInformes : Form
    {
        public frmInformes()
        {
            InitializeComponent();
            CargarInformes();
        }

        private void CargarInformes()
        {
            cmbInforme.Items.Clear();
            cmbInforme.Items.Add("Facturas por Cliente");
            cmbInforme.Items.Add("Productos más vendidos");
            cmbInforme.Items.Add("Empleados por Rol");

            cmbInforme.SelectedIndexChanged += cmbInforme_SelectedIndexChanged;
        }

        private void cmbInforme_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbOrdenadoPor.Items.Clear();

            switch (cmbInforme.SelectedItem.ToString())
            {
                case "Facturas por Cliente":
                    cmbOrdenadoPor.Items.AddRange(new string[] { "Número Factura", "Cliente", "Empleado", "Fecha", "Total" });
                    break;

                case "Productos más vendidos":
                    cmbOrdenadoPor.Items.AddRange(new string[] { "Producto", "Cantidad Vendida", "Categoría", "Precio Total" });
                    break;

                case "Empleados por Rol":
                    cmbOrdenadoPor.Items.AddRange(new string[] { "Nombre Empleado", "Rol", "Fecha Ingreso", "Fecha Retiro" });
                    break;
            }

            if (cmbOrdenadoPor.Items.Count > 0)
                cmbOrdenadoPor.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (cmbInforme.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Informe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbInforme.Focus();
                return;
            }

            if (dtpFechaInicio.Value > dtpFechaFinal.Value)
            {
                MessageBox.Show("La Fecha Inicio no puede ser mayor que la Fecha Final.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dtpFechaInicio.Focus();
                return;
            }

            if (cmbFormato.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Formato para el informe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbFormato.Focus();
                return;
            }

            MostrarInforme();
        }

        private void MostrarInforme()
        {
            dgvInforme.Rows.Clear();
            dgvInforme.Columns.Clear();

            switch (cmbInforme.SelectedItem.ToString())
            {
                case "Facturas por Cliente":
                    dgvInforme.Columns.Add("NroFactura", "Número Factura");
                    dgvInforme.Columns.Add("Cliente", "Cliente");
                    dgvInforme.Columns.Add("Empleado", "Empleado");
                    dgvInforme.Columns.Add("Fecha", "Fecha");
                    dgvInforme.Columns.Add("Total", "Total");

                    dgvInforme.Rows.Add("F001", "Juan Pérez", "Ana", "2026-02-20", "1500");
                    dgvInforme.Rows.Add("F002", "María López", "Carlos", "2026-02-21", "2500");
                    break;

                case "Productos más vendidos":
                    dgvInforme.Columns.Add("Producto", "Producto");
                    dgvInforme.Columns.Add("Cantidad", "Cantidad Vendida");
                    dgvInforme.Columns.Add("Categoria", "Categoría");
                    dgvInforme.Columns.Add("Total", "Precio Total");

                    dgvInforme.Rows.Add("Laptop", 10, "Electrónica", 6500);
                    dgvInforme.Rows.Add("Camisa", 50, "Ropa", 1000);
                    break;

                case "Empleados por Rol":
                    dgvInforme.Columns.Add("Nombre", "Nombre Empleado");
                    dgvInforme.Columns.Add("Rol", "Rol");
                    dgvInforme.Columns.Add("FechaIngreso", "Fecha Ingreso");
                    dgvInforme.Columns.Add("FechaRetiro", "Fecha Retiro");

                    dgvInforme.Rows.Add("Ana Pérez", "Administrador", "2022-01-10", "");
                    dgvInforme.Rows.Add("Carlos Gómez", "Vendedor", "2023-03-15", "");
                    break;
            }
        }
    }
}