using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmLista_Facturas
    {
        private DataGridView dgvFacturas;
        private Panel panelBotones;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;

        private void InitializeComponent()
        {
            panelBotones = new Panel();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            dgvFacturas = new DataGridView();

            panelBotones.Dock = DockStyle.Top;
            panelBotones.Height = 50;
            panelBotones.BackColor = System.Drawing.Color.LightGray;

            btnNuevo.Text = "Nuevo";
            btnNuevo.Left = 10;
            btnNuevo.Top = 12;

            btnEditar.Text = "Editar";
            btnEditar.Left = 100;
            btnEditar.Top = 12;

            btnEliminar.Text = "Eliminar";
            btnEliminar.Left = 190;
            btnEliminar.Top = 12;

            panelBotones.Controls.Add(btnNuevo);
            panelBotones.Controls.Add(btnEditar);
            panelBotones.Controls.Add(btnEliminar);

            dgvFacturas.Dock = DockStyle.Fill;
            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.MultiSelect = false;

            this.Controls.Add(dgvFacturas);
            this.Controls.Add(panelBotones);
            this.Text = "Lista de Facturas";
            this.ClientSize = new System.Drawing.Size(900, 450);
        }
    }
}