using System;
using System.Windows.Forms;

namespace pryVectoresSoria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] meses = new string[12] { "enero", "febrero","marzo","abril","mayo","junio","julio","agosto","septiembre","octubre","noviembre","diciembre" };
        decimal[]importes = new decimal[12];

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbMeses.Items.Clear();
            for (Int32 i = 0; i < meses.Length; i++)
            {
                cmbMeses.Items.Add(meses[i]);
            }
           cmbMeses.SelectedIndex = 0;
        }

        private void bntCargar_Click(object sender, EventArgs e)
        {
            Int32 i  = cmbMeses.SelectedIndex;
            decimal importe=Convert.ToDecimal(txtImporte.Text);
            importes[i] = importes[i] + importe;
            listar();
        }

        private void btnListarConFor_Click(object sender, EventArgs e)
        {
            dgbListadoDatos.Rows.Clear();
            
            for (Int32 i = 0; i < meses.Length; i++) 
            {
                dgbListadoDatos.Rows.Add(meses[i], importes[i]);
            }
        }

        private void btnListarConWhile_Click(object sender, EventArgs e)
        {
            listar();
        }
        private void listar()
        {
            Int32 i = 0;
            dgbListadoDatos.Rows.Clear();
            while (i < meses.Length)
            {
                dgbListadoDatos.Rows.Add(meses[i], importes[i]);
                i++;
            }

        }
    }
}
