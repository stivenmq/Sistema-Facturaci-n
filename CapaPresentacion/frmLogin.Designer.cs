using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox pictureBox; // Imagen izquierda
        private Panel panelFormulario;  // Panel derecho con inputs
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Formulario
            this.ClientSize = new System.Drawing.Size(600, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Pantalla de Login";

            // PictureBox para imagen izquierda
            pictureBox = new PictureBox()
            {
                Location = new Point(0, 0),
                Size = new Size(250, 300),
                BackColor = Color.LightGray
            };

            // Panel derecho para formulario
            panelFormulario = new Panel()
            {
                Location = new Point(250, 0),
                Size = new Size(350, 300),
                BackColor = Color.White
            };

            // Labels y TextBoxes
            lblUsuario = new Label() { Text = "Usuario:", Location = new Point(30, 50), AutoSize = true };
            txtUsuario = new TextBox() { Location = new Point(120, 50), Width = 200 };

            lblPassword = new Label() { Text = "Contraseña:", Location = new Point(30, 100), AutoSize = true };
            txtPassword = new TextBox() { Location = new Point(120, 100), Width = 200, UseSystemPasswordChar = true };

            btnLogin = new Button()
            {
                Text = "Ingresar",
                Location = new Point(120, 150),
                Width = 100,
                Height = 30
            };
            btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // Agregar controles al panel derecho
            panelFormulario.Controls.Add(lblUsuario);
            panelFormulario.Controls.Add(txtUsuario);
            panelFormulario.Controls.Add(lblPassword);
            panelFormulario.Controls.Add(txtPassword);
            panelFormulario.Controls.Add(btnLogin);

            // Agregar PictureBox y panel al Form
            this.Controls.Add(pictureBox);
            this.Controls.Add(panelFormulario);

            this.Load += new EventHandler(this.frmLogin_Load);
        }
    }
}