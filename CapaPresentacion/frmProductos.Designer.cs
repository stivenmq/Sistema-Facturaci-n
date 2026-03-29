using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    partial class frmProductos
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblNombre, lblCodigo, lblPrecioCompra, lblPrecioVenta, lblCantidad, lblCategoria;
        private TextBox txtNombre, txtCodigo, txtPrecioCompra, txtPrecioVenta, txtCantidad;
        private ComboBox cmbCategoria;
        private Button btnAceptar, btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // Labels y TextBoxes
            lblNombre = new Label() { Text = "Nombre:", Top = 20, Left = 20, Width = 120 };
            txtNombre = new TextBox() { Top = 20, Left = 150, Width = 200 };

            lblCantidad = new Label() { Text = "Cantidad:", Top = 20, Left = 400, Width = 80 };
            txtCantidad = new TextBox() { Top = 20, Left = 480, Width = 80 };

            lblCodigo = new Label() { Text = "Código:", Top = 60, Left = 20, Width = 120 };
            txtCodigo = new TextBox() { Top = 60, Left = 150, Width = 200 };

            lblCategoria = new Label() { Text = "Categoría:", Top = 60, Left = 400, Width = 80 };
            cmbCategoria = new ComboBox() { Top = 60, Left = 480, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };

            lblPrecioCompra = new Label() { Text = "Precio Compra:", Top = 100, Left = 20, Width = 120 };
            txtPrecioCompra = new TextBox() { Top = 100, Left = 150, Width = 200 };

            lblPrecioVenta = new Label() { Text = "Precio Venta:", Top = 140, Left = 20, Width = 120 };
            txtPrecioVenta = new TextBox() { Top = 140, Left = 150, Width = 200 };

            // Botones
            int formWidth = 620;
            int spaceBetween = 20;
            int totalButtonWidth = 80 + 80 + spaceBetween;
            int startX = (formWidth - totalButtonWidth) / 2;
            int btnTop = 200;

            btnAceptar = new Button() { Text = "Aceptar", Top = btnTop, Left = startX, Width = 80 };
            btnCancelar = new Button() { Text = "Cancelar", Top = btnTop, Left = startX + 80 + spaceBetween, Width = 80 };

            btnAceptar.Click += new System.EventHandler(btnAceptar_Click);
            btnCancelar.Click += new System.EventHandler(btnCancelar_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(formWidth, 260);
            this.Text = "Producto";

            // Agregar controles
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(txtCantidad);

            this.Controls.Add(lblCodigo);
            this.Controls.Add(txtCodigo);
            this.Controls.Add(lblCategoria);
            this.Controls.Add(cmbCategoria);

            this.Controls.Add(lblPrecioCompra);
            this.Controls.Add(txtPrecioCompra);

            this.Controls.Add(lblPrecioVenta);
            this.Controls.Add(txtPrecioVenta);

            this.Controls.Add(btnAceptar);
            this.Controls.Add(btnCancelar);
        }
    }
}