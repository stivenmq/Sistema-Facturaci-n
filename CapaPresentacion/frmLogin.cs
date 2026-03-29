using System;
using System.Windows.Forms;
using System.Drawing;
using Pantallas_Sistema_facturacion.CapaNegocio; // capa de negocio

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Cargar la imagen desde Resources
            pictureBox.Image = Properties.Resources.LoginImage;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingrese el usuario", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Ingrese la contraseña", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Validar usuario usando la capa de negocio
            N_Login negocio = new N_Login();
            bool acceso = negocio.ValidarUsuario(txtUsuario.Text, txtPassword.Text);

            if (acceso)
            {
                frmPrincipal frm = new frmPrincipal();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Sistema",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}