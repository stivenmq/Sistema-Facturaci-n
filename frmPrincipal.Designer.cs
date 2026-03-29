using System.Windows.Forms;
using System.Drawing;

namespace Pantallas_Sistema_facturacion
{
    partial class frmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelMenu;
        private Panel panelTop;
        private Panel panelContenedor;

        private Button btnClientes;
        private Button btnProductos;
        private Button btnCategorias;
        private Button btnFacturas;
        private Button btnEmpleados;
        private Button btnRoles;
        private Button btnInformes;
        private Button btnSeguridad;
        private Button btnAyuda;
        private Button btnAcercaDe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMenu = new Panel();
            this.panelTop = new Panel();
            this.panelContenedor = new Panel();

            this.btnClientes = new Button();
            this.btnProductos = new Button();
            this.btnCategorias = new Button();
            this.btnFacturas = new Button();
            this.btnEmpleados = new Button();
            this.btnRoles = new Button();
            this.btnInformes = new Button();
            this.btnSeguridad = new Button();
            this.btnAyuda = new Button();
            this.btnAcercaDe = new Button();

            // PANEL MENU
            this.panelMenu.BackColor = Color.FromArgb(33, 37, 41);
            this.panelMenu.Dock = DockStyle.Left;
            this.panelMenu.Width = 220;

            // PANEL TOP
            this.panelTop.BackColor = Color.FromArgb(52, 58, 64);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 50;

            // PANEL CONTENEDOR
            this.panelContenedor.Dock = DockStyle.Fill;
            this.panelContenedor.BackColor = Color.White;

            // AGREGAR BOTONES AL PANEL
            this.panelMenu.Controls.Add(this.btnClientes);
            this.panelMenu.Controls.Add(this.btnProductos);
            this.panelMenu.Controls.Add(this.btnCategorias);
            this.panelMenu.Controls.Add(this.btnFacturas);
            this.panelMenu.Controls.Add(this.btnEmpleados);
            this.panelMenu.Controls.Add(this.btnRoles);
            this.panelMenu.Controls.Add(this.btnInformes);
            this.panelMenu.Controls.Add(this.btnSeguridad);
            this.panelMenu.Controls.Add(this.btnAyuda);
            this.panelMenu.Controls.Add(this.btnAcercaDe);

            // FORM PRINCIPAL
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelMenu);
            this.Text = "Sistema de Facturación";
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
