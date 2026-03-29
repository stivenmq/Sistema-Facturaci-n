using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmRolEmpleado : Form
    {
        public bool Activo { get; set; }
        public string NombreRol { get; set; }
        public string DescripcionRol { get; set; }

        public frmRolEmpleado()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            chkActivo.Checked = Activo;
            txtNombreRol.Text = NombreRol;
            txtDescripcion.Text = DescripcionRol;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreRol.Text))
            {
                MessageBox.Show("Ingrese el Nombre del Rol.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombreRol.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                MessageBox.Show("Ingrese la Descripción del Rol.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDescripcion.Focus();
                return;
            }

            Activo = chkActivo.Checked;
            NombreRol = txtNombreRol.Text.Trim();
            DescripcionRol = txtDescripcion.Text.Trim();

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