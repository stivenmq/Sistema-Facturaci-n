using System;
using System.Windows.Forms;
using Pantallas_Sistema_facturacion.CapaNegocio;
using Pantallas_Sistema_facturacion.CapaEntidad;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    public partial class frmLista_Productos : Form
    {
        private N_Productos negocioProductos = new N_Productos();

        public frmLista_Productos()
        {
            InitializeComponent();
            ConfigurarGrid();
            AsociarEventos();
            CargarProductos();
        }

        private void ConfigurarGrid()
        {
            dgvProductos.Columns.Clear();

            dgvProductos.Columns.Add("Id", "ID");
            dgvProductos.Columns.Add("Nombre", "Nombre");
            dgvProductos.Columns.Add("Codigo", "Código");
            dgvProductos.Columns.Add("PrecioCompra", "Precio Compra");
            dgvProductos.Columns.Add("PrecioVenta", "Precio Venta");
            dgvProductos.Columns.Add("Cantidad", "Cantidad");
            dgvProductos.Columns.Add("Categoria", "Categoría");

            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void CargarProductos()
        {
            dgvProductos.Rows.Clear();
            var lista = negocioProductos.ListarProductos(); // Trae List<Producto>

            foreach (Producto prod in lista)
            {
                dgvProductos.Rows.Add(
                    prod.Id,
                    prod.Nombre,
                    prod.Codigo,
                    prod.PrecioCompra,
                    prod.PrecioVenta,
                    prod.Cantidad,
                    prod.Categoria
                );
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmProductos frm = new frmProductos();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Producto nuevo = new Producto
                {
                    Nombre = frm.Nombre,
                    Codigo = frm.Codigo,
                    PrecioCompra = frm.PrecioCompra,
                    PrecioVenta = frm.PrecioVenta,
                    Cantidad = frm.Cantidad,
                    Categoria = frm.Categoria
                };
                negocioProductos.InsertarProducto(nuevo);
                CargarProductos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                var fila = dgvProductos.SelectedRows[0];
                Producto prodEditar = new Producto
                {
                    Id = Convert.ToInt32(fila.Cells["Id"].Value),
                    Nombre = fila.Cells["Nombre"].Value.ToString(),
                    Codigo = fila.Cells["Codigo"].Value.ToString(),
                    PrecioCompra = Convert.ToDecimal(fila.Cells["PrecioCompra"].Value),
                    PrecioVenta = Convert.ToDecimal(fila.Cells["PrecioVenta"].Value),
                    Cantidad = Convert.ToInt32(fila.Cells["Cantidad"].Value),
                    Categoria = fila.Cells["Categoria"].Value.ToString()
                };

                frmProductos frm = new frmProductos
                {
                    Nombre = prodEditar.Nombre,
                    Codigo = prodEditar.Codigo,
                    PrecioCompra = prodEditar.PrecioCompra,
                    PrecioVenta = prodEditar.PrecioVenta,
                    Cantidad = prodEditar.Cantidad,
                    Categoria = prodEditar.Categoria
                };

                frm.CargarDatos();

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    prodEditar.Nombre = frm.Nombre;
                    prodEditar.Codigo = frm.Codigo;
                    prodEditar.PrecioCompra = frm.PrecioCompra;
                    prodEditar.PrecioVenta = frm.PrecioVenta;
                    prodEditar.Cantidad = frm.Cantidad;
                    prodEditar.Categoria = frm.Categoria;

                    negocioProductos.ActualizarProducto(prodEditar);
                    CargarProductos();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count > 0)
            {
                var fila = dgvProductos.SelectedRows[0];
                int id = Convert.ToInt32(fila.Cells["Id"].Value);

                if (MessageBox.Show($"¿Desea eliminar el producto {fila.Cells["Nombre"].Value}?", "Eliminar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    negocioProductos.EliminarProducto(id);
                    CargarProductos();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}