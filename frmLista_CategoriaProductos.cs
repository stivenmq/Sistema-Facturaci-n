using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmLista_CategoriaProductos : Form
    {
        public frmLista_CategoriaProductos()
        {
            InitializeComponent();
            ConfigurarGrid();
            AsociarEventos();
        }

        private void ConfigurarGrid()
        {
            dgvCategorias.Columns.Add("Id", "ID");
            dgvCategorias.Columns.Add("NombreCategoria", "Nombre Categoría");
            dgvCategorias.Columns.Add("Activo", "Activo");

            // Datos de ejemplo
            dgvCategorias.Rows.Add(1, "Electrónica", true);
            dgvCategorias.Rows.Add(2, "Ropa", true);
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmCategoria_Productos frm = new frmCategoria_Productos();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                dgvCategorias.Rows.Add(
                    dgvCategorias.Rows.Count + 1,
                    frm.NombreCategoria,
                    frm.Activo
                );
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.SelectedRows.Count > 0)
            {
                var fila = dgvCategorias.SelectedRows[0];

                frmCategoria_Productos frm = new frmCategoria_Productos
                {
                    NombreCategoria = fila.Cells["NombreCategoria"].Value.ToString(),
                    Activo = Convert.ToBoolean(fila.Cells["Activo"].Value)
                };

                frm.CargarDatos();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    fila.Cells["NombreCategoria"].Value = frm.NombreCategoria;
                    fila.Cells["Activo"].Value = frm.Activo;
                }
            }
            else
            {
                MessageBox.Show("Seleccione una categoría para editar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.SelectedRows.Count > 0)
            {
                var fila = dgvCategorias.SelectedRows[0];

                if (MessageBox.Show(
                    $"¿Desea eliminar la categoría {fila.Cells["NombreCategoria"].Value}?",
                    "Eliminar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvCategorias.Rows.Remove(fila);
                }
            }
            else
            {
                MessageBox.Show("Seleccione una categoría para eliminar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}