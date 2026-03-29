using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    partial class frmEmpleados
    {
        private TextBox txtNombre, txtDocumento, txtDireccion, txtTelefono, txtEmail, txtDatosAdicionales;
        private ComboBox cmbRol;
        private DateTimePicker dtpIngreso, dtpRetiro;
        private Button btnAceptar, btnCancelar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(850, 400);
            this.Text = "Empleado";

            // IZQUIERDA
            Label lblNombre = new Label() { Text = "Nombre:", Top = 20, Left = 20 };
            txtNombre = new TextBox() { Top = 20, Left = 150, Width = 250 };

            Label lblDocumento = new Label() { Text = "Documento:", Top = 60, Left = 20 };
            txtDocumento = new TextBox() { Top = 60, Left = 150, Width = 250 };

            Label lblDireccion = new Label() { Text = "Dirección:", Top = 100, Left = 20 };
            txtDireccion = new TextBox() { Top = 100, Left = 150, Width = 250 };

            Label lblTelefono = new Label() { Text = "Teléfono:", Top = 140, Left = 20 };
            txtTelefono = new TextBox() { Top = 140, Left = 150, Width = 250 };

            Label lblEmail = new Label() { Text = "Email:", Top = 180, Left = 20 };
            txtEmail = new TextBox() { Top = 180, Left = 150, Width = 250 };

            // DERECHA
            Label lblRol = new Label() { Text = "Rol:", Top = 20, Left = 450 };
            cmbRol = new ComboBox() { Top = 20, Left = 600, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblIngreso = new Label() { Text = "Fecha Ingreso:", Top = 60, Left = 450 };
            dtpIngreso = new DateTimePicker() { Top = 60, Left = 600, Width = 200 };

            Label lblRetiro = new Label() { Text = "Fecha Retiro:", Top = 100, Left = 450 };
            dtpRetiro = new DateTimePicker() { Top = 100, Left = 600, Width = 200 };

            Label lblDatos = new Label() { Text = "Datos Adicionales:", Top = 140, Left = 450 };
            txtDatosAdicionales = new TextBox() { Top = 140, Left = 600, Width = 200 };

            btnAceptar = new Button() { Text = "Aceptar", Top = 300, Left = 300 };
            btnCancelar = new Button() { Text = "Cancelar", Top = 300, Left = 400 };

            btnAceptar.Click += new System.EventHandler(btnAceptar_Click);
            btnCancelar.Click += new System.EventHandler(btnCancelar_Click);

            this.Controls.AddRange(new Control[]
            {
                lblNombre, txtNombre,
                lblDocumento, txtDocumento,
                lblDireccion, txtDireccion,
                lblTelefono, txtTelefono,
                lblEmail, txtEmail,
                lblRol, cmbRol,
                lblIngreso, dtpIngreso,
                lblRetiro, dtpRetiro,
                lblDatos, txtDatosAdicionales,
                btnAceptar, btnCancelar
            });
        }
    }
}