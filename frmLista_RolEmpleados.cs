using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmLista_RolEmpleados : Form
    {
        public frmLista_RolEmpleados()
        {
            InitializeComponent();
            ConfigurarGrid();
            AsociarEventos();
        }

        private void ConfigurarGrid()
        {
            dgvRoles.Columns.Add("Id", "ID");
            dgvRoles.Columns.Add("Activo", "Activo");
            dgvRoles.Columns.Add("NombreRol", "Nombre Rol");
            dgvRoles.Columns.Add("Descripcion", "Descripción");

            dgvRoles.Rows.Add(1, true, "Administrador", "Control total del sistema");
            dgvRoles.Rows.Add(2, true, "Vendedor", "Gestión de ventas");
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmRolEmpleado frm = new frmRolEmpleado();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                dgvRoles.Rows.Add(
                    dgvRoles.Rows.Count + 1,
                    frm.Activo,
                    frm.NombreRol,
                    frm.DescripcionRol
                );
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count > 0)
            {
                var fila = dgvRoles.SelectedRows[0];

                frmRolEmpleado frm = new frmRolEmpleado
                {
                    Activo = Convert.ToBoolean(fila.Cells["Activo"].Value),
                    NombreRol = fila.Cells["NombreRol"].Value.ToString(),
                    DescripcionRol = fila.Cells["Descripcion"].Value.ToString()
                };

                frm.CargarDatos();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    fila.Cells["Activo"].Value = frm.Activo;
                    fila.Cells["NombreRol"].Value = frm.NombreRol;
                    fila.Cells["Descripcion"].Value = frm.DescripcionRol;
                }
            }
            else
            {
                MessageBox.Show("Seleccione un rol para editar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count > 0)
            {
                var fila = dgvRoles.SelectedRows[0];

                if (MessageBox.Show(
                    $"¿Desea eliminar el rol {fila.Cells["NombreRol"].Value}?",
                    "Eliminar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvRoles.Rows.Remove(fila);
                }
            }
        }
    }
}