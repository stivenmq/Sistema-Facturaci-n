using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmCategoria_Productos
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblNombreCategoria;
        private TextBox txtNombreCategoria;
        private CheckBox chkActivo;
        private Button btnAceptar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNombreCategoria = new Label()
            {
                Text = "Nombre Categoría:",
                Top = 30,
                Left = 20,
                Width = 130
            };

            txtNombreCategoria = new TextBox()
            {
                Top = 30,
                Left = 160,
                Width = 200
            };

            chkActivo = new CheckBox()
            {
                Text = "Activo",
                Top = 70,
                Left = 160
            };

            btnAceptar = new Button()
            {
                Text = "Aceptar",
                Top = 120,
                Left = 120,
                Width = 80
            };

            btnCancelar = new Button()
            {
                Text = "Cancelar",
                Top = 120,
                Left = 220,
                Width = 80
            };

            btnAceptar.Click += new System.EventHandler(btnAceptar_Click);
            btnCancelar.Click += new System.EventHandler(btnCancelar_Click);

            this.ClientSize = new System.Drawing.Size(400, 180);
            this.Text = "Categoría de Producto";

            this.Controls.Add(lblNombreCategoria);
            this.Controls.Add(txtNombreCategoria);
            this.Controls.Add(chkActivo);
            this.Controls.Add(btnAceptar);
            this.Controls.Add(btnCancelar);
        }
    }
}