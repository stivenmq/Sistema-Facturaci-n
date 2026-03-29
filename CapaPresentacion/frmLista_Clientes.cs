using System;
using System.Windows.Forms;
using Pantallas_Sistema_facturacion.CapaNegocio;
using Pantallas_Sistema_facturacion.CapaEntidad;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    public partial class frmLista_Clientes : Form
    {
        private N_Clientes negocioClientes = new N_Clientes();

        public frmLista_Clientes()
        {
            InitializeComponent();
            ConfigurarGrid();
            AsociarEventos();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvClientes.Columns.Clear();
            dgvClientes.Columns.Add("Id", "ID");
            dgvClientes.Columns.Add("Nombre", "Nombre");
            dgvClientes.Columns.Add("Documento", "Documento");
            dgvClientes.Columns.Add("Direccion", "Dirección");
            dgvClientes.Columns.Add("Telefono", "Teléfono");
            dgvClientes.Columns.Add("Email", "Email");

            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void CargarDatos()
        {
            dgvClientes.Rows.Clear();
            var lista = negocioClientes.ListarClientes();

            foreach (Cliente cliente in lista)
            {
                dgvClientes.Rows.Add(
                    cliente.Id,
                    cliente.Nombre,
                    cliente.Documento,
                    cliente.Direccion,
                    cliente.Telefono,
                    cliente.Email
                );
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmClientes frm = new frmClientes();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                Cliente nuevoCliente = new Cliente
                {
                    Nombre = frm.Nombre,
                    Documento = frm.Documento,
                    Direccion = frm.Direccion,
                    Telefono = frm.Telefono,
                    Email = frm.Email
                };
                negocioClientes.InsertarCliente(nuevoCliente);
                CargarDatos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var fila = dgvClientes.SelectedRows[0];
            Cliente clienteEditar = new Cliente
            {
                Id = Convert.ToInt32(fila.Cells["Id"].Value),
                Nombre = fila.Cells["Nombre"].Value.ToString(),
                Documento = fila.Cells["Documento"].Value.ToString(),
                Direccion = fila.Cells["Direccion"].Value.ToString(),
                Telefono = fila.Cells["Telefono"].Value.ToString(),
                Email = fila.Cells["Email"].Value.ToString()
            };

            frmClientes frm = new frmClientes
            {
                Nombre = clienteEditar.Nombre,
                Documento = clienteEditar.Documento,
                Direccion = clienteEditar.Direccion,
                Telefono = clienteEditar.Telefono,
                Email = clienteEditar.Email
            };

            frm.CargarDatos();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                clienteEditar.Nombre = frm.Nombre;
                clienteEditar.Documento = frm.Documento;
                clienteEditar.Direccion = frm.Direccion;
                clienteEditar.Telefono = frm.Telefono;
                clienteEditar.Email = frm.Email;

                negocioClientes.ActualizarCliente(clienteEditar);
                CargarDatos();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var fila = dgvClientes.SelectedRows[0];
            int idCliente = Convert.ToInt32(fila.Cells["Id"].Value);

            if (MessageBox.Show($"¿Desea eliminar al cliente {fila.Cells["Nombre"].Value}?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                negocioClientes.EliminarCliente(idCliente);
                CargarDatos();
            }
        }
    }
}