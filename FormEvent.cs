using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class FormEvent : Form
    {
        public string SelectedChoice { get; private set; }

        public FormEvent()
        {
            InitializeComponent();
            SelectedChoice = null;
        }

        private void btnChoiceA_Click(object sender, System.EventArgs e)
        {
            SelectedChoice = "A";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnChoiceB_Click(object sender, System.EventArgs e)
        {
            SelectedChoice = "B";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnChoiceC_Click(object sender, System.EventArgs e)
        {
            SelectedChoice = "C";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
