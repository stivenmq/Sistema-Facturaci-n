using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmLista_Usuarios : Form
    {
        public frmLista_Usuarios()
        {
            InitializeComponent();
            ConfigurarGrid();
            AsociarEventos();
        }

        private void ConfigurarGrid()
        {
            dgvUsuarios.Columns.Add("Id", "ID");
            dgvUsuarios.Columns.Add("Empleado", "Empleado");
            dgvUsuarios.Columns.Add("Usuario", "Usuario");
            dgvUsuarios.Columns.Add("Clave", "Clave");

            // Datos de ejemplo
            dgvUsuarios.Rows.Add(1, "Ana Pérez", "ana", "1234");
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmAdminSeguridad frm = new frmAdminSeguridad();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                dgvUsuarios.Rows.Add(
                    dgvUsuarios.Rows.Count + 1,
                    frm.Empleado,
                    frm.Usuario,
                    frm.Clave
                );
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                var fila = dgvUsuarios.SelectedRows[0];
                frmAdminSeguridad frm = new frmAdminSeguridad
                {
                    Empleado = fila.Cells["Empleado"].Value.ToString(),
                    Usuario = fila.Cells["Usuario"].Value.ToString(),
                    Clave = fila.Cells["Clave"].Value.ToString()
                };

                frm.CargarDatos();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    fila.Cells["Empleado"].Value = frm.Empleado;
                    fila.Cells["Usuario"].Value = frm.Usuario;
                    fila.Cells["Clave"].Value = frm.Clave;
                }
            }
            else
            {
                MessageBox.Show("Seleccione un usuario para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                var fila = dgvUsuarios.SelectedRows[0];
                if (MessageBox.Show($"¿Desea eliminar el usuario {fila.Cells["Usuario"].Value}?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dgvUsuarios.Rows.Remove(fila);
                }
            }
        }
    }
}