using System;
using System.Drawing;
using System.Windows.Forms;
using Pantallas_Sistema_facturacion.CapaPresentacion;

namespace Pantallas_Sistema_facturacion
{
    public partial class frmPrincipal : Form
    {
        private Label lblTitulo; // Label para mostrar el título en el panel contenedor

        public frmPrincipal()
        {
            InitializeComponent();
            ConfigurarBotones(); // configuramos los botones dinámicamente
            ConfigurarTitulo();  // configuramos el título inicial
        }

        private void ConfigurarTitulo()
        {
            lblTitulo = new Label()
            {
                Text = "Sistema de Facturación",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.LightGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelContenedor.Controls.Add(lblTitulo);
            lblTitulo.BringToFront();
        }

        private void ConfigurarBotones()
        {
            Button[] botones = {
                btnClientes, btnProductos, btnCategorias, btnFacturas,
                btnEmpleados, btnRoles, btnInformes,
                btnSeguridad, btnAyuda, btnAcercaDe
            };

            string[] textos = {
                "Clientes", "Productos", "Categorías", "Facturas",
                "Empleados", "Roles", "Informes",
                "Seguridad", "Ayuda", "Acerca de"
            };

            int top = 20;

            for (int i = 0; i < botones.Length; i++)
            {
                botones[i].Text = textos[i];
                botones[i].ForeColor = Color.White;
                botones[i].FlatStyle = FlatStyle.Flat;
                botones[i].FlatAppearance.BorderSize = 0;
                botones[i].Width = 200;
                botones[i].Height = 35;
                botones[i].Left = 10;
                botones[i].Top = top;
                botones[i].Font = new Font("Segoe UI", 9F);
                botones[i].BackColor = Color.FromArgb(33, 37, 41);

                top += 45;
            }

            // Botón Salir al fondo
            Button btnSalir = new Button()
            {
                Text = "Salir",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(220, 53, 69),
                FlatStyle = FlatStyle.Flat,
                Width = 200,
                Height = 35,
                Font = new Font("Segoe UI", 9F),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Bottom
            };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += BtnSalir_Click;
            panelMenu.Controls.Add(btnSalir);

            // Asociar eventos originales
            btnClientes.Click += btnClientes_Click;
            btnProductos.Click += btnProductos_Click;
            btnCategorias.Click += btnCategorias_Click;
            btnFacturas.Click += btnFacturas_Click;
            btnEmpleados.Click += btnEmpleados_Click;
            btnRoles.Click += btnRolEmpleados_Click;
            btnInformes.Click += btnInformes_Click;
            btnSeguridad.Click += btnSeguridad_Click;
            btnAyuda.Click += btnAyuda_Click;
            btnAcercaDe.Click += btnAcercaDe_Click;
        }

        // FUNCION GENÉRICA PARA ABRIR FORMULARIOS
        private void AbrirFormulario(Form frm)
        {
            panelContenedor.Controls.Clear();
            frm.TopLevel = false;
            frm.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(frm);
            frm.Show();

            // Ocultar título cuando se abra un formulario
            lblTitulo.Visible = false;
        }

        // MÉTODOS DE EVENTOS MODIFICADOS
        private void btnClientes_Click(object sender, EventArgs e) => AbrirFormulario(new frmLista_Clientes());
        private void btnProductos_Click(object sender, EventArgs e) => AbrirFormulario(new frmLista_Productos());
        private void btnCategorias_Click(object sender, EventArgs e) => AbrirFormulario(new frmLista_CategoriaProductos());
        private void btnFacturas_Click(object sender, EventArgs e) => AbrirFormulario(new frmLista_Facturas());
        private void btnEmpleados_Click(object sender, EventArgs e) => AbrirFormulario(new frmLista_Empleados());
        private void btnRolEmpleados_Click(object sender, EventArgs e) => AbrirFormulario(new frmLista_RolEmpleados());
        private void btnInformes_Click(object sender, EventArgs e) => AbrirFormulario(new frmInformes());
        private void btnSeguridad_Click(object sender, EventArgs e) => AbrirFormulario(new frmAdminSeguridad());
        private void btnAyuda_Click(object sender, EventArgs e) => AbrirFormulario(new frmAyuda());
        private void btnAcercaDe_Click(object sender, EventArgs e) => AbrirFormulario(new frmAcercaDe());

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Close();
        }
    }
}