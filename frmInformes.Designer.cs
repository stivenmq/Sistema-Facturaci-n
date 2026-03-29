using System.Windows.Forms;

namespace Pantallas_Sistema_facturacion
{
    partial class frmInformes
    {
        private ComboBox cmbInforme, cmbOrdenadoPor, cmbFormato;
        private DateTimePicker dtpFechaInicio, dtpFechaFinal;
        private Button btnGenerar;
        private DataGridView dgvInforme;

        private void InitializeComponent()
        {
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Text = "Informes";

            // IZQUIERDA
            Label lblInforme = new Label() { Text = "Seleccione Informe:", Top = 20, Left = 20 };
            cmbInforme = new ComboBox() { Top = 40, Left = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblOrdenado = new Label() { Text = "Ordenado por:", Top = 80, Left = 20 };
            cmbOrdenadoPor = new ComboBox() { Top = 100, Left = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblFormato = new Label() { Text = "Formato:", Top = 140, Left = 20 };
            cmbFormato = new ComboBox() { Top = 160, Left = 20, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFormato.Items.AddRange(new string[] { "Pantalla", "PDF", "Excel" });

            // DERECHA
            Label lblFechaInicio = new Label() { Text = "Fecha Inicio:", Top = 20, Left = 300 };
            dtpFechaInicio = new DateTimePicker() { Top = 40, Left = 300, Width = 200 };

            Label lblFechaFinal = new Label() { Text = "Fecha Final:", Top = 80, Left = 300 };
            dtpFechaFinal = new DateTimePicker() { Top = 100, Left = 300, Width = 200 };

            // BOTON GENERAR
            btnGenerar = new Button() { Text = "Generar Informe", Top = 200, Left = 350, Width = 200 };
            btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);

            // DATA GRID
            dgvInforme = new DataGridView()
            {
                Top = 250,
                Left = 20,
                Width = 850,
                Height = 220,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            // Agregar controles
            this.Controls.Add(lblInforme);
            this.Controls.Add(cmbInforme);
            this.Controls.Add(lblOrdenado);
            this.Controls.Add(cmbOrdenadoPor);
            this.Controls.Add(lblFormato);
            this.Controls.Add(cmbFormato);

            this.Controls.Add(lblFechaInicio);
            this.Controls.Add(dtpFechaInicio);
            this.Controls.Add(lblFechaFinal);
            this.Controls.Add(dtpFechaFinal);

            this.Controls.Add(btnGenerar);
            this.Controls.Add(dgvInforme);
        }
    }
}