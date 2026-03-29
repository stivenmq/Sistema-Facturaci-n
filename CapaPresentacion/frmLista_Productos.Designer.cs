using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    partial class frmLista_Productos
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvProductos;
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
            this.dgvProductos = new DataGridView();

            this.panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            // panelBotones
            this.panelBotones.BackColor = System.Drawing.Color.LightGray;
            this.panelBotones.Controls.Add(this.btnNuevo);
            this.panelBotones.Controls.Add(this.btnEditar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Dock = DockStyle.Top;
            this.panelBotones.Height = 50;

            // btnNuevo
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Left = 10;
            this.btnNuevo.Top = 12;
            this.btnNuevo.Width = 80;

            // btnEditar
            this.btnEditar.Text = "Editar";
            this.btnEditar.Left = 100;
            this.btnEditar.Top = 12;
            this.btnEditar.Width = 80;

            // btnEliminar
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Left = 190;
            this.btnEliminar.Top = 12;
            this.btnEliminar.Width = 80;

            // dgvProductos
            this.dgvProductos.Dock = DockStyle.Fill;
            this.dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.MultiSelect = false;

            // frmLista_Productos
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvProductos);
            this.Controls.Add(this.panelBotones);
            this.Text = "Lista de Productos";

            this.panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
        }
    }
}