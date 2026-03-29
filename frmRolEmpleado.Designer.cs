using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmRolEmpleado
    {
        private CheckBox chkActivo;
        private TextBox txtNombreRol;
        private TextBox txtDescripcion;
        private Button btnAceptar;
        private Button btnCancelar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(800, 180);
            this.Text = "Rol de Empleado";

            chkActivo = new CheckBox()
            {
                Text = "Activo",
                Top = 30,
                Left = 20
            };

            Label lblNombre = new Label()
            {
                Text = "Nombre Rol:",
                Top = 30,
                Left = 120
            };

            txtNombreRol = new TextBox()
            {
                Top = 30,
                Left = 220,
                Width = 180
            };

            Label lblDescripcion = new Label()
            {
                Text = "Descripción:",
                Top = 30,
                Left = 420
            };

            txtDescripcion = new TextBox()
            {
                Top = 30,
                Left = 520,
                Width = 200
            };

            btnAceptar = new Button()
            {
                Text = "Aceptar",
                Top = 90,
                Left = 300
            };

            btnCancelar = new Button()
            {
                Text = "Cancelar",
                Top = 90,
                Left = 400
            };

            btnAceptar.Click += new System.EventHandler(btnAceptar_Click);
            btnCancelar.Click += new System.EventHandler(btnCancelar_Click);

            this.Controls.Add(chkActivo);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombreRol);
            this.Controls.Add(lblDescripcion);
            this.Controls.Add(txtDescripcion);
            this.Controls.Add(btnAceptar);
            this.Controls.Add(btnCancelar);
        }
    }
}