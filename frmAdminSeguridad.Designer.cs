using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmAdminSeguridad
    {
        private ComboBox cmbEmpleado;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private Button btnAceptar;
        private Button btnCancelar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(500, 220);
            this.Text = "Administración de Seguridad";

            Label lblEmpleado = new Label() { Text = "Empleado:", Top = 30, Left = 20, Width = 100 };
            cmbEmpleado = new ComboBox() { Top = 50, Left = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblUsuario = new Label() { Text = "Usuario:", Top = 90, Left = 20, Width = 100 };
            txtUsuario = new TextBox() { Top = 110, Left = 20, Width = 200 };

            Label lblClave = new Label() { Text = "Clave:", Top = 150, Left = 20, Width = 100 };
            txtClave = new TextBox() { Top = 170, Left = 20, Width = 200, PasswordChar = '*' };

            btnAceptar = new Button() { Text = "Aceptar", Top = 120, Left = 250, Width = 100 };
            btnCancelar = new Button() { Text = "Cancelar", Top = 160, Left = 250, Width = 100 };

            btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            this.Controls.Add(lblEmpleado);
            this.Controls.Add(cmbEmpleado);
            this.Controls.Add(lblUsuario);
            this.Controls.Add(txtUsuario);
            this.Controls.Add(lblClave);
            this.Controls.Add(txtClave);
            this.Controls.Add(btnAceptar);
            this.Controls.Add(btnCancelar);
        }
    }
}