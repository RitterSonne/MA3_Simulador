using System;
using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class FormNewGame : Form
    {
        private ComboBox cmbIdeologia;
        private ComboBox cmbPais;

        public FormNewGame()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string paisSeleccionado = cmbPais?.SelectedItem?.ToString() ?? "MEX";
            if (string.IsNullOrWhiteSpace(txtPlayerName.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del presidente.");
                return;
            }
            string playerName = txtPlayerName.Text.Trim();
            string difficulty = cmbDifficulty.SelectedItem?.ToString() ?? "Normal";
            int totalTurns = (int)nudTurns.Value;
            // Create shared game state (Partida) and pass it to the game form
            var partida = new Models.Partida(playerName, difficulty, totalTurns, paisSeleccionado);
            var formGame = new FormGame(partida);
            // Show the game form owned by the main menu so returning to menu works when the game closes
            var ownerWindow = this.Owner as IWin32Window;
            if (ownerWindow != null)
                formGame.Show(ownerWindow);
            else
                formGame.Show();
            this.Close();
        }

       
    }
}
