using System;
using System.Linq;
using System.Windows.Forms;
using MA3_Simulador.Models;

namespace MA3_Simulador
{
    public class FormMilitar : Form
    {
        private Partida _partida;
        private ComboBox cbOrigen;
        private ComboBox cbDestino;
        private NumericUpDown nudTropas;
        private Button btnEnviar;
        private ListBox lstPendientes;
        private Button btnCerrar;

        // New controls for recruitment and tech
        private NumericUpDown nudReclutar;
        private ComboBox cbReclutarDestino;
        private Button btnReclutar;
        private Button btnMejorarTec;

        public FormMilitar(Partida partida)
        {
            _partida = partida;
            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            this.Text = "Acciones Militares";
            this.Size = new System.Drawing.Size(520, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lbl1 = new Label { Text = "Origen:", Left = 10, Top = 10, Width = 60 };
            cbOrigen = new ComboBox { Left = 80, Top = 8, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            var lbl2 = new Label { Text = "Destino:", Left = 10, Top = 44, Width = 60 };
            cbDestino = new ComboBox { Left = 80, Top = 42, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

            var lbl3 = new Label { Text = "Tropas:", Left = 10, Top = 78, Width = 60 };
            nudTropas = new NumericUpDown { Left = 80, Top = 76, Width = 100, Minimum = 1, Maximum = 1000, Value = 1 };

            btnEnviar = new Button { Text = "Enviar Orden", Left = 300, Top = 74, Width = 120 };
            btnEnviar.Click += BtnEnviar_Click;

            lstPendientes = new ListBox { Left = 10, Top = 120, Width = 490, Height = 160 };

            // Recruitment controls
            var lblRe = new Label { Text = "Reclutar:" , Left = 10, Top = 290, Width = 60 };
            nudReclutar = new NumericUpDown { Left = 80, Top = 288, Width = 100, Minimum = 1, Maximum = 1000, Value = 10 };
            cbReclutarDestino = new ComboBox { Left = 190, Top = 286, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            btnReclutar = new Button { Text = "Reclutar", Left = 400, Top = 284, Width = 100 };
            btnReclutar.Click += BtnReclutar_Click;

            // Tech upgrade
            btnMejorarTec = new Button { Text = "Mejorar Tecnología", Left = 10, Top = 330, Width = 180 };
            btnMejorarTec.Click += BtnMejorarTec_Click;

            btnCerrar = new Button { Text = "Cerrar", Left = 380, Top = 330, Width = 120 };
            btnCerrar.Click += (s, e) => this.Close();

            this.Controls.Add(lbl1);
            this.Controls.Add(cbOrigen);
            this.Controls.Add(lbl2);
            this.Controls.Add(cbDestino);
            this.Controls.Add(lbl3);
            this.Controls.Add(nudTropas);
            this.Controls.Add(btnEnviar);
            this.Controls.Add(lstPendientes);

            this.Controls.Add(lblRe);
            this.Controls.Add(nudReclutar);
            this.Controls.Add(cbReclutarDestino);
            this.Controls.Add(btnReclutar);

            this.Controls.Add(btnMejorarTec);
            this.Controls.Add(btnCerrar);
        }

        private void LoadData()
        {
            cbOrigen.Items.Clear();
            cbDestino.Items.Clear();
            cbReclutarDestino.Items.Clear();

            var territorios = _partida.Mapa.Territorios.Values.ToList();

            // Origenes: territorios del jugador
            foreach (var t in territorios.Where(t => t.DuenoId == Partida.DuenoJugador))
                cbOrigen.Items.Add(new ComboboxItem(t.Id, t.Nombre + $" ({t.Tropas} tropas)"));

            // Destinos: todos territorios
            foreach (var t in territorios)
                cbDestino.Items.Add(new ComboboxItem(t.Id, t.Nombre + $" (Dueno: {_partida.Mapa.NombreDueno(t.DuenoId)})"));

            // Destinos posibles para reclutar: territorios propios
            foreach (var t in territorios.Where(t => t.DuenoId == Partida.DuenoJugador))
                cbReclutarDestino.Items.Add(new ComboboxItem(t.Id, t.Nombre + $" ({t.Tropas} tropas)"));

            if (cbOrigen.Items.Count > 0) cbOrigen.SelectedIndex = 0;
            if (cbDestino.Items.Count > 0) cbDestino.SelectedIndex = 0;
            if (cbReclutarDestino.Items.Count > 0) cbReclutarDestino.SelectedIndex = 0;

            RefreshPendientes();
        }

        private void RefreshPendientes()
        {
            lstPendientes.Items.Clear();
            foreach (var o in _partida.OrdenesPendientes)
            {
                lstPendientes.Items.Add($"{o.OrigenId} -> {o.DestinoId} : {o.Tropas} {(o.EsAtaque ? "(ATAQUE)" : "(MOVER)")}");
            }
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            if (cbOrigen.SelectedItem == null || cbDestino.SelectedItem == null)
            {
                MessageBox.Show("Selecciona origen y destino.");
                return;
            }

            var origen = ((ComboboxItem)cbOrigen.SelectedItem).Id;
            var destino = ((ComboboxItem)cbDestino.SelectedItem).Id;
            int tropas = (int)nudTropas.Value;

            string err = _partida.EncolarOrden(origen, destino, tropas);
            if (err != null)
            {
                MessageBox.Show(err, "Orden no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Orden encolada.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void BtnReclutar_Click(object sender, EventArgs e)
        {
            if (cbReclutarDestino.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un territorio para asignar las tropas reclutadas.");
                return;
            }

            var destinoId = ((ComboboxItem)cbReclutarDestino.SelectedItem).Id;
            int cantidad = (int)nudReclutar.Value;

            string res = _partida.ReclutarTropas(destinoId, cantidad);
            MessageBox.Show(res, "Reclutamiento", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }

        private void BtnMejorarTec_Click(object sender, EventArgs e)
        {
            string res = _partida.MejorarTecnologiaMilitar(1);
            MessageBox.Show(res, "Tecnología Militar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }

        // Helper class to show id+label in combobox
        private class ComboboxItem
        {
            public string Id { get; }
            public string Label { get; }
            public ComboboxItem(string id, string label) { Id = id; Label = label; }
            public override string ToString() { return Label; }
        }
    }
}
