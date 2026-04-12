using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MA3_Simulador.Models;

namespace MA3_Simulador
{
    public class FormInfraestructura : Form
    {
        private Partida _partida;
        private ListBox lstEdificios;
        private ComboBox cbTipos;
        private Button btnConstruir;
        private Button btnVenderRecurso;
        private ComboBox cbRecursos;
        private NumericUpDown nudCantidad;
        private Button btnCerrar;
        private Button btnVenderEdificio;

        public FormInfraestructura(Partida partida)
        {
            _partida = partida;
            InitializeComponents();
            LoadData();
        }

        private void InitializeComponents()
        {
            this.Text = "Infraestructura";
            this.Size = new System.Drawing.Size(520, 480);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lstEdificios = new ListBox { Left = 10, Top = 10, Width = 490, Height = 200 };

            cbTipos = new ComboBox { Left = 10, Top = 220, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            btnConstruir = new Button { Left = 270, Top = 218, Width = 120, Text = "Construir" };
            btnConstruir.Click += BtnConstruir_Click;

            cbRecursos = new ComboBox { Left = 10, Top = 260, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            nudCantidad = new NumericUpDown { Left = 220, Top = 258, Width = 80, Minimum = 1, Maximum = 10000, Value = 10 };
            btnVenderRecurso = new Button { Left = 310, Top = 256, Width = 120, Text = "Vender Recurso" };
            btnVenderRecurso.Click += BtnVenderRecurso_Click;

            btnVenderEdificio = new Button { Left = 10, Top = 300, Width = 220, Text = "Vender / Demoler Edificio" };
            btnVenderEdificio.Click += BtnVenderEdificio_Click;

            btnCerrar = new Button { Left = 380, Top = 420, Width = 120, Text = "Cerrar" };
            btnCerrar.Click += (s, e) => this.Close();

            this.Controls.Add(lstEdificios);
            this.Controls.Add(cbTipos);
            this.Controls.Add(btnConstruir);
            this.Controls.Add(cbRecursos);
            this.Controls.Add(nudCantidad);
            this.Controls.Add(btnVenderRecurso);
            this.Controls.Add(btnVenderEdificio);
            this.Controls.Add(btnCerrar);
        }

        private void LoadData()
        {
            lstEdificios.Items.Clear();
            foreach (var e in _partida.Economia.Edificios)
                lstEdificios.Items.Add(e); // add object so we can retrieve Id

            cbTipos.Items.Clear();
            var catalog = _partida.Economia.ObtenerCatalogoEdificios();
            foreach (var kv in catalog)
                cbTipos.Items.Add(new ComboItem(kv.Key, $"{kv.Key} - Costo: ${kv.Value.Item1}, Tiempo: {kv.Value.Item2}"));

            cbRecursos.Items.Clear();
            foreach (var r in _partida.Economia.Recursos.Keys)
                cbRecursos.Items.Add(r);

            if (cbTipos.Items.Count > 0) cbTipos.SelectedIndex = 0;
            if (cbRecursos.Items.Count > 0) cbRecursos.SelectedIndex = 0;
        }

        private void BtnConstruir_Click(object sender, EventArgs e)
        {
            if (cbTipos.SelectedItem == null) { MessageBox.Show("Selecciona un tipo de edificio."); return; }
            var tipo = ((ComboItem)cbTipos.SelectedItem).Id;
            var res = _partida.Economia.ConstruirEdificio(tipo, tipo);
            _partida.RegistrarAccion($"Construcción solicitada: {tipo}");
            MessageBox.Show(res);
            LoadData();
        }

        private void BtnVenderRecurso_Click(object sender, EventArgs e)
        {
            if (cbRecursos.SelectedItem == null) { MessageBox.Show("Selecciona un recurso."); return; }
            string tipo = cbRecursos.SelectedItem.ToString();
            int cantidad = (int)nudCantidad.Value;
            float ingreso = _partida.Economia.VenderRecurso(tipo, cantidad);
            if (ingreso <= 0) MessageBox.Show("No hay suficiente recurso para vender.");
            else
            {
                _partida.RegistrarAccion($"Venta recurso: {tipo} x{cantidad} -> +${ingreso:F0}");
                MessageBox.Show($"Ingresos por venta: ${ingreso:F0}");
            }
            LoadData();
        }

        private void BtnVenderEdificio_Click(object sender, EventArgs e)
        {
            if (lstEdificios.SelectedItem == null) { MessageBox.Show("Selecciona un edificio para vender/demoler."); return; }
            var seleccionado = lstEdificios.SelectedItem as Edificio;
            if (seleccionado == null) { MessageBox.Show("Elemento seleccionado inválido."); return; }

            string res = _partida.Economia.VenderEdificio(seleccionado.Id);
            _partida.RegistrarAccion($"Edificio vendido/demolido: {seleccionado.Nombre} ({seleccionado.Tipo}).");
            MessageBox.Show(res);
            LoadData();
        }

        private class ComboItem
        {
            public string Id { get; }
            public string Label { get; }
            public ComboItem(string id, string label) { Id = id; Label = label; }
            public override string ToString() { return Label; }
        }
    }
}
