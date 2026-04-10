using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class FormTurnSummary : Form
    {
        public FormTurnSummary()
        {
            InitializeComponent();
            Load += FormTurnSummary_Load;
        }

        private void FormTurnSummary_Load(object sender, System.EventArgs e)
        {
            lstChanges.Items.Clear();
            lstChanges.Items.Add("Aprobación +2");
            lstChanges.Items.Add("Inflación +1");
            lstChanges.Items.Add("PIB +0.3%");
            lstChanges.Items.Add("Desempleo -0.5%");
            lstChanges.Items.Add("Gasto en salud +50");
            lstChanges.Items.Add("Inversión en defensa +30");
            lstChanges.Items.Add("Protestas menores");
            lstChanges.Items.Add("Mejora en empleo juvenil");
            lstChanges.Items.Add("Relaciones exteriores estables");
        }

        private void btnContinue_Click(object sender, System.EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
