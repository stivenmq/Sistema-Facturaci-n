using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    partial class frmLista_Clientes
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvClientes;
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
            this.dgvClientes = new DataGridView();

            this.panelBotones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();

            // panelBotones
            this.panelBotones.BackColor = System.Drawing.Color.LightGray;
            this.panelBotones.Controls.AddRange(new Control[] { btnNuevo, btnEditar, btnEliminar });
            this.panelBotones.Dock = DockStyle.Top;
            this.panelBotones.Height = 50;
            this.panelBotones.Name = "panelBotones";

            // btnNuevo
            this.btnNuevo.Location = new System.Drawing.Point(10, 12);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(80, 25);
            this.btnNuevo.Text = "Nuevo";

            // btnEditar
            this.btnEditar.Location = new System.Drawing.Point(100, 12);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(80, 25);
            this.btnEditar.Text = "Editar";

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(190, 12);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(80, 25);
            this.btnEliminar.Text = "Eliminar";

            // dgvClientes
            this.dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientes.Dock = DockStyle.Fill;
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Name = "dgvClientes";

            // frmLista_Clientes
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.dgvClientes);
            this.Controls.Add(this.panelBotones);
            this.Text = "Lista de Clientes";
            this.Name = "frmLista_Clientes";

            this.panelBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false);
        }
    }
}