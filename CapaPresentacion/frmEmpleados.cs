using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    public partial class frmEmpleados : Form
    {
        public string NombreEmpleado { get; set; }
        public string Documento { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string RolEmpleado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaRetiro { get; set; }
        public string DatosAdicionales { get; set; }

        public frmEmpleados()
        {
            InitializeComponent();
            CargarRoles();
        }

        private void CargarRoles()
        {
            cmbRol.Items.AddRange(new string[]
            {
                "Administrador",
                "Vendedor",
                "Supervisor"
            });
        }

        public void CargarDatos()
        {
            txtNombre.Text = NombreEmpleado;
            txtDocumento.Text = Documento;
            txtDireccion.Text = Direccion;
            txtTelefono.Text = Telefono;
            txtEmail.Text = Email;
            cmbRol.SelectedItem = RolEmpleado;
            dtpIngreso.Value = FechaIngreso == DateTime.MinValue ? DateTime.Now : FechaIngreso;
            if (FechaRetiro.HasValue)
                dtpRetiro.Value = FechaRetiro.Value;
            txtDatosAdicionales.Text = DatosAdicionales;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el Nombre del Empleado.");
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("Ingrese el Documento.");
                txtDocumento.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("Ingrese la Dirección.");
                txtDireccion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese el Teléfono.");
                txtTelefono.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Ingrese el Email.");
                txtEmail.Focus();
                return;
            }

            if (!Regex.IsMatch(txtEmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ingrese un Email válido.");
                txtEmail.Focus();
                return;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un Rol.");
                cmbRol.Focus();
                return;
            }

            NombreEmpleado = txtNombre.Text.Trim();
            Documento = txtDocumento.Text.Trim();
            Direccion = txtDireccion.Text.Trim();
            Telefono = txtTelefono.Text.Trim();
            Email = txtEmail.Text.Trim();
            RolEmpleado = cmbRol.SelectedItem.ToString();
            FechaIngreso = dtpIngreso.Value;
            FechaRetiro = dtpRetiro.Value;
            DatosAdicionales = txtDatosAdicionales.Text.Trim();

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