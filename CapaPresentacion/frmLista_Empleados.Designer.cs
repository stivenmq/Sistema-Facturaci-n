using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion.CapaPresentacion
{
    partial class frmLista_Empleados
    {
        private DataGridView dgvEmpleados;
        private Panel panelBotones;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(900, 450);
            this.Text = "Lista de Empleados";

            panelBotones = new Panel() { Dock = DockStyle.Top, Height = 50, BackColor = System.Drawing.Color.LightGray };
            btnNuevo = new Button() { Text = "Nuevo", Left = 10, Top = 12 };
            btnEditar = new Button() { Text = "Editar", Left = 100, Top = 12 };
            btnEliminar = new Button() { Text = "Eliminar", Left = 190, Top = 12 };

            panelBotones.Controls.AddRange(new Control[] { btnNuevo, btnEditar, btnEliminar });

            dgvEmpleados = new DataGridView() { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };

            this.Controls.Add(dgvEmpleados);
            this.Controls.Add(panelBotones);
        }
    }
}