using System;
using System.Windows.Forms;
using MA3_Simulador.Models;

namespace MA3_Simulador
{
    public class FormEconomia : Form
    {
        private Partida _partida;
        private ListBox lstPolicies;
        private Button btnAplicar;
        private Button btnCerrar;

        public FormEconomia(Partida partida)
        {
            _partida = partida;
            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            this.Text = "Acciones Económicas";
            this.Size = new System.Drawing.Size(420, 360);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lstPolicies = new ListBox { Left = 10, Top = 10, Width = 380, Height = 240 };
            btnAplicar = new Button { Text = "Aplicar Política", Left = 10, Top = 260, Width = 160 };
            btnCerrar = new Button { Text = "Cerrar", Left = 230, Top = 260, Width = 160 };

            btnAplicar.Click += BtnAplicar_Click;
            btnCerrar.Click += (s, e) => this.Close();

            this.Controls.Add(lstPolicies);
            this.Controls.Add(btnAplicar);
            this.Controls.Add(btnCerrar);
        }

        private void LoadData()
        {
            lstPolicies.Items.Clear();
            lstPolicies.Items.Add("Plan de Vivienda Pública");
            lstPolicies.Items.Add("Aranceles a la Importación");
            lstPolicies.Items.Add("Inversión en Ciberdefensa");
            lstPolicies.Items.Add("Subsidio a la Agricultura");
            lstPolicies.Items.Add("Reducción de Impuestos Corporativos");
        }

        private void BtnAplicar_Click(object sender, EventArgs e)
        {
            if (lstPolicies.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una política.");
                return;
            }

            string sel = lstPolicies.SelectedItem.ToString();
            string resultado = _partida.Economia.AplicarPolitica(sel);
            _partida.RegistrarAccion($"Política aplicada: {sel}");
            MessageBox.Show(resultado, "Economía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
