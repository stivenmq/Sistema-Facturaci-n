using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmLista_Facturas : Form
    {
        public frmLista_Facturas()
        {
            InitializeComponent();
            ConfigurarGrid();
            AsociarEventos();
        }

        private void ConfigurarGrid()
        {
            dgvFacturas.Columns.Add("Id", "ID");
            dgvFacturas.Columns.Add("NroFactura", "Nro Factura");
            dgvFacturas.Columns.Add("Cliente", "Cliente");
            dgvFacturas.Columns.Add("Empleado", "Empleado");
            dgvFacturas.Columns.Add("Total", "Total");
            dgvFacturas.Columns.Add("Estado", "Estado");

            // Datos de ejemplo
            dgvFacturas.Rows.Add(1, "F001", "Juan Pérez", "Ana López", 1500, "Pagada");
            dgvFacturas.Rows.Add(2, "F002", "Carlos Ruiz", "Mario Díaz", 2200, "Pendiente");
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmFacturas frm = new frmFacturas();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                dgvFacturas.Rows.Add(
                    dgvFacturas.Rows.Count + 1,
                    frm.NroFactura,
                    frm.Cliente,
                    frm.Empleado,
                    frm.TotalFactura,
                    frm.EstadoFactura
                );
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                var fila = dgvFacturas.SelectedRows[0];

                frmFacturas frm = new frmFacturas
                {
                    NroFactura = fila.Cells["NroFactura"].Value.ToString(),
                    Cliente = fila.Cells["Cliente"].Value.ToString(),
                    Empleado = fila.Cells["Empleado"].Value.ToString(),
                    TotalFactura = Convert.ToDecimal(fila.Cells["Total"].Value),
                    EstadoFactura = fila.Cells["Estado"].Value.ToString()
                };

                frm.CargarDatos();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    fila.Cells["NroFactura"].Value = frm.NroFactura;
                    fila.Cells["Cliente"].Value = frm.Cliente;
                    fila.Cells["Empleado"].Value = frm.Empleado;
                    fila.Cells["Total"].Value = frm.TotalFactura;
                    fila.Cells["Estado"].Value = frm.EstadoFactura;
                }
            }
            else
            {
                MessageBox.Show("Seleccione una factura para editar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                var fila = dgvFacturas.SelectedRows[0];

                if (MessageBox.Show(
                    $"¿Desea eliminar la factura {fila.Cells["NroFactura"].Value}?",
                    "Eliminar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvFacturas.Rows.Remove(fila);
                }
            }
        }
    }
}