using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class FormTurnSummary : Form
    {
        private IEnumerable<string> _summaryLines;

        public FormTurnSummary(IEnumerable<string> summary = null)
        {
            InitializeComponent();
            _summaryLines = summary ?? Enumerable.Empty<string>();
            Load += FormTurnSummary_Load;
        }

        private void FormTurnSummary_Load(object sender, System.EventArgs e)
        {
            lstChanges.Items.Clear();
            if (_summaryLines != null && _summaryLines.Any())
            {
                foreach (var s in _summaryLines)
                    lstChanges.Items.Add(s);
            }
            else
            {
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
        }

        private void btnContinue_Click(object sender, System.EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
