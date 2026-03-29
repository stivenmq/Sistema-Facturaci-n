using System;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmCategoria_Productos : Form
    {
        public string NombreCategoria { get; set; }
        public bool Activo { get; set; }

        public frmCategoria_Productos()
        {
            InitializeComponent();
        }

        public void CargarDatos()
        {
            txtNombreCategoria.Text = NombreCategoria;
            chkActivo.Checked = Activo;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreCategoria.Text))
            {
                MessageBox.Show("Ingrese el nombre de la categoría.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombreCategoria.Focus();
                return;
            }

            NombreCategoria = txtNombreCategoria.Text.Trim();
            Activo = chkActivo.Checked;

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