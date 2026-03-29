using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmFacturas
    {
        private TextBox txtNroFactura, txtDescuento, txtTotal, txtDetalles;
        private ComboBox cmbCliente, cmbEmpleado, cmbMes, cmbEstado;
        private DateTimePicker dtpFecha;
        private Button btnAceptar, btnCancelar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(800, 350);
            this.Text = "Factura";

            // IZQUIERDA
            Label lblNro = new Label() { Text = "Nro Factura:", Top = 20, Left = 20 };
            txtNroFactura = new TextBox() { Top = 20, Left = 130, Width = 200 };

            Label lblCliente = new Label() { Text = "Cliente:", Top = 60, Left = 20 };
            cmbCliente = new ComboBox() { Top = 60, Left = 130, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblEmpleado = new Label() { Text = "Empleado:", Top = 100, Left = 20 };
            cmbEmpleado = new ComboBox() { Top = 100, Left = 130, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblDescuento = new Label() { Text = "Descuento:", Top = 140, Left = 20 };
            txtDescuento = new TextBox() { Top = 140, Left = 130, Width = 200 };

            Label lblTotal = new Label() { Text = "Total:", Top = 180, Left = 20 };
            txtTotal = new TextBox() { Top = 180, Left = 130, Width = 200 };

            Label lblDetalles = new Label() { Text = "Detalles:", Top = 220, Left = 20 };
            txtDetalles = new TextBox() { Top = 220, Left = 130, Width = 200 };

            // DERECHA
            Label lblFecha = new Label() { Text = "Fecha:", Top = 20, Left = 420 };
            dtpFecha = new DateTimePicker() { Top = 20, Left = 520, Width = 200 };

            Label lblMes = new Label() { Text = "Mes:", Top = 60, Left = 420 };
            cmbMes = new ComboBox() { Top = 60, Left = 520, Width = 200 };

            Label lblEstado = new Label() { Text = "Estado:", Top = 100, Left = 420 };
            cmbEstado = new ComboBox() { Top = 100, Left = 520, Width = 200 };

            btnAceptar = new Button() { Text = "Aceptar", Top = 280, Left = 300 };
            btnCancelar = new Button() { Text = "Cancelar", Top = 280, Left = 400 };

            btnAceptar.Click += new System.EventHandler(btnAceptar_Click);
            btnCancelar.Click += new System.EventHandler(btnCancelar_Click);

            this.Controls.AddRange(new Control[] {
                lblNro, txtNroFactura, lblCliente, cmbCliente,
                lblEmpleado, cmbEmpleado, lblDescuento, txtDescuento,
                lblTotal, txtTotal, lblDetalles, txtDetalles,
                lblFecha, dtpFecha, lblMes, cmbMes,
                lblEstado, cmbEstado, btnAceptar, btnCancelar
            });
        }
    }
}