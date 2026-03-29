using System;
using System.Data;
using System.Windows.Forms;
using Pantallas_Sistema_facturacion.CapaDatos; // Para AccesoDatos
using Pantallas_Sistema_facturacion.CapaEntidad; // Si necesitas entidades de empleado
using Pantallas_Sistema_facturacion.CapaNegocio; // Si luego agregas lógica de negocio

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    public partial class frmLista_Empleados : Form
    {
        private AccesoDatos accesoDatos;

        public frmLista_Empleados()
        {
            InitializeComponent();
            accesoDatos = new AccesoDatos();
            ConfigurarGrid();
            AsociarEventos();
            CargarEmpleados();
        }

        private void ConfigurarGrid()
        {
            dgvEmpleados.Columns.Clear();
            dgvEmpleados.Columns.Add("Id", "ID");
            dgvEmpleados.Columns.Add("Nombre", "Nombre");
            dgvEmpleados.Columns.Add("Documento", "Documento");
            dgvEmpleados.Columns.Add("Telefono", "Teléfono");
            dgvEmpleados.Columns.Add("Email", "Email");
            dgvEmpleados.Columns.Add("Rol", "Rol");

            dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.MultiSelect = false;
            dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void AsociarEventos()
        {
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void CargarEmpleados()
        {
            dgvEmpleados.Rows.Clear();
            try
            {
                string consulta = "SELECT Id, Nombre, Documento, Telefono, Email, Rol FROM Empleados";
                DataTable dt = accesoDatos.EjecutarConsulta(consulta);
                foreach (DataRow fila in dt.Rows)
                {
                    dgvEmpleados.Rows.Add(
                        fila["Id"],
                        fila["Nombre"],
                        fila["Documento"],
                        fila["Telefono"],
                        fila["Email"],
                        fila["Rol"]
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            frmEmpleados frm = new frmEmpleados();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string comando = $@"
                        INSERT INTO Empleados (Nombre, Documento, Telefono, Email, Rol, FechaIngreso, FechaRetiro, DatosAdicionales)
                        VALUES (
                            '{frm.NombreEmpleado.Replace("'", "''")}',
                            '{frm.Documento.Replace("'", "''")}',
                            '{frm.Telefono.Replace("'", "''")}',
                            '{frm.Email.Replace("'", "''")}',
                            '{frm.RolEmpleado.Replace("'", "''")}',
                            '{frm.FechaIngreso:yyyy-MM-dd}',
                            {(frm.FechaRetiro.HasValue ? $"'{frm.FechaRetiro:yyyy-MM-dd}'" : "NULL")},
                            '{frm.DatosAdicionales.Replace("'", "''")}'
                        )";

                    accesoDatos.EjecutarComando(comando);
                    CargarEmpleados();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar empleado: " + ex.Message);
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un empleado para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var fila = dgvEmpleados.SelectedRows[0];
            int id = Convert.ToInt32(fila.Cells["Id"].Value);

            frmEmpleados frm = new frmEmpleados
            {
                NombreEmpleado = fila.Cells["Nombre"].Value.ToString(),
                Documento = fila.Cells["Documento"].Value.ToString(),
                Telefono = fila.Cells["Telefono"].Value.ToString(),
                Email = fila.Cells["Email"].Value.ToString(),
                RolEmpleado = fila.Cells["Rol"].Value.ToString()
            };
            frm.CargarDatos();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string comando = $@"
                        UPDATE Empleados
                        SET Nombre = '{frm.NombreEmpleado.Replace("'", "''")}',
                            Documento = '{frm.Documento.Replace("'", "''")}',
                            Telefono = '{frm.Telefono.Replace("'", "''")}',
                            Email = '{frm.Email.Replace("'", "''")}',
                            Rol = '{frm.RolEmpleado.Replace("'", "''")}',
                            FechaIngreso = '{frm.FechaIngreso:yyyy-MM-dd}',
                            FechaRetiro = {(frm.FechaRetiro.HasValue ? $"'{frm.FechaRetiro:yyyy-MM-dd}'" : "NULL")},
                            DatosAdicionales = '{frm.DatosAdicionales.Replace("'", "''")}'
                        WHERE Id = {id}";

                    accesoDatos.EjecutarComando(comando);
                    CargarEmpleados();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar empleado: " + ex.Message);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un empleado para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var fila = dgvEmpleados.SelectedRows[0];
            int id = Convert.ToInt32(fila.Cells["Id"].Value);

            if (MessageBox.Show($"¿Desea eliminar el empleado {fila.Cells["Nombre"].Value}?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    accesoDatos.EjecutarComando($"DELETE FROM Empleados WHERE Id = {id}");
                    CargarEmpleados();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar empleado: " + ex.Message);
                }
            }
        }
    }
}