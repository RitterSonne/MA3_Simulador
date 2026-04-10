using System;
using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class FormMainMenu : Form
    {
        public FormMainMenu()
        {
            InitializeComponent();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            using (var form = new FormNewGame())
            {
                form.ShowDialog(this);
            }
        }

        private void btnLoadGame_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No implementado");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
