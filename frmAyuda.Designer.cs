using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmAyuda
    {
        private WebBrowser webBrowser1;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Text = "Ayuda";

            webBrowser1 = new WebBrowser()
            {
                Dock = DockStyle.Fill
            };

            this.Controls.Add(webBrowser1);
        }
    }
}