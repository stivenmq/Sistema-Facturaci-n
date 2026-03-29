using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmLista_Usuarios
    {
        private DataGridView dgvUsuarios;
        private Panel panelBotones;
        private Button btnNuevo, btnEditar, btnEliminar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "Lista de Usuarios";

            panelBotones = new Panel() { Dock = DockStyle.Top, Height = 50, BackColor = System.Drawing.Color.LightGray };
            btnNuevo = new Button() { Text = "Nuevo", Left = 10, Top = 12, Width = 80 };
            btnEditar = new Button() { Text = "Editar", Left = 100, Top = 12, Width = 80 };
            btnEliminar = new Button() { Text = "Eliminar", Left = 190, Top = 12, Width = 80 };

            panelBotones.Controls.Add(btnNuevo);
            panelBotones.Controls.Add(btnEditar);
            panelBotones.Controls.Add(btnEliminar);

            dgvUsuarios = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            this.Controls.Add(dgvUsuarios);
            this.Controls.Add(panelBotones);
        }
    }
}