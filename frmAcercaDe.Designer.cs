using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmAcercaDe
    {
        private Panel panelInfo;
        private Label lblTitulo;
        private TextBox txtInfo;
        private Button btnCerrar;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Text = "Acerca De";

            panelInfo = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            lblTitulo = new Label()
            {
                Text = "Sistema de Facturación",
                Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold),
                Top = 10,
                Left = 10,
                AutoSize = true
            };

            txtInfo = new TextBox()
            {
                Top = 50,
                Left = 10,
                Width = 460,
                Height = 180,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "Versión: 1.0\nDesarrollador: Edwin Stiven Muñoz Quiceno\nCopyright © 2026\n\nEste sistema está diseñado para gestionar clientes, productos, facturas y seguridad en la empresa."
            };

            btnCerrar = new Button()
            {
                Text = "Cerrar",
                Top = 240,
                Left = 380,
                Width = 80
            };

            btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            panelInfo.Controls.Add(lblTitulo);
            panelInfo.Controls.Add(txtInfo);
            panelInfo.Controls.Add(btnCerrar);

            this.Controls.Add(panelInfo);
        }
    }
}