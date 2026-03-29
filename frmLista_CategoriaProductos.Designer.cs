using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmLista_CategoriaProductos
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvCategorias;
        private Panel panelBotones;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelBotones = new Panel();
            this.btnNuevo = new Button();
            this.btnEditar = new Button();
            this.btnEliminar = new Button();
            this.dgvCategorias = new DataGridView();

            this.panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).BeginInit();
            this.SuspendLayout();

            // panelBotones
            this.panelBotones.BackColor = System.Drawing.Color.LightGray;
            this.panelBotones.Controls.Add(this.btnNuevo);
            this.panelBotones.Controls.Add(this.btnEditar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Dock = DockStyle.Top;
            this.panelBotones.Size = new System.Drawing.Size(600, 50);

            // btnNuevo
            this.btnNuevo.Location = new System.Drawing.Point(10, 12);
            this.btnNuevo.Size = new System.Drawing.Size(80, 25);
            this.btnNuevo.Text = "Nuevo";

            // btnEditar
            this.btnEditar.Location = new System.Drawing.Point(100, 12);
            this.btnEditar.Size = new System.Drawing.Size(80, 25);
            this.btnEditar.Text = "Editar";

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(190, 12);
            this.btnEliminar.Size = new System.Drawing.Size(80, 25);
            this.btnEliminar.Text = "Eliminar";

            // dgvCategorias
            this.dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategorias.Dock = DockStyle.Fill;
            this.dgvCategorias.MultiSelect = false;
            this.dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.dgvCategorias);
            this.Controls.Add(this.panelBotones);
            this.Text = "Lista de Categorías";

            this.panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorias)).EndInit();
            this.ResumeLayout(false);
        }
    }
}