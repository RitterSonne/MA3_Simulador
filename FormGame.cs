using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MA3_Simulador.Models;
using MA3_Simulador.MapaMilitar;

namespace MA3_Simulador
{
    public partial class FormGame : Form
    {
        private Partida _partida;
        private string _selectedTerritorioId;
        private Dictionary<string, Rectangle> _markerBounds = new Dictionary<string, Rectangle>();

        public FormGame(Partida partida)
        {
            InitializeComponent();
            _partida = partida;

            // 1. CALIBRACIÓN POR RECUADROS: POSICIÓN EXACTA SOBRE EL TEXTO
            CalibrarPuntosMapa();

            this.Size = new Size(1250, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            ConfigurarPantallaYMapa();
            ActualizarTodo();
        }

        private void CalibrarPuntosMapa()
        {
            var c = _partida.Mapa.CoordenadasNormalized;

            // X e Y ajustados para caer en el cuadro del nombre según tu imagen
            c["MEX"] = new PointF(0.34f, 0.14f); // Sobre "MEXICO"
            c["GTM"] = new PointF(0.30f, 0.23f); // Sobre "GUATEMALA"
            c["SLV"] = new PointF(0.30f, 0.27f); // Sobre "EL SALVADOR"
            c["HND"] = new PointF(0.40f, 0.21f); // Sobre "HONDURAS"
            c["NIC"] = new PointF(0.45f, 0.24f); // Sobre "NICARAGUA"
            c["CRI"] = new PointF(0.40f, 0.33f); // Sobre "COSTA RICA"
            c["PAN"] = new PointF(0.47f, 0.33f); // Sobre "PANAMA"

            c["CUB"] = new PointF(0.49f, 0.13f); // Sobre "CUBA"
            c["DOM"] = new PointF(0.58f, 0.16f); // Sobre "REPUBLICA DOMINICANA"
            c["PRI"] = new PointF(0.62f, 0.17f); // Sobre "PRI"

            c["COL"] = new PointF(0.56f, 0.29f); // Sobre "COLOMBIA" (Más arriba)
            c["VEN"] = new PointF(0.62f, 0.26f); // Sobre "VENEZUELA"
            c["ECU"] = new PointF(0.42f, 0.40f); // Sobre "ECUADOR"
            c["PER"] = new PointF(0.55f, 0.51f); // Sobre "PERU"
            c["BOL"] = new PointF(0.63f, 0.53f); // Sobre "BOLIVIA"
            c["BRA"] = new PointF(0.80f, 0.45f); // Sobre "BRAZIL" (Más a la derecha)
            c["PRY"] = new PointF(0.71f, 0.62f); // Sobre "PARAGUAY"
            c["URY"] = new PointF(0.83f, 0.72f); // Sobre "URUGUAY"
            c["ARG"] = new PointF(0.64f, 0.70f); // Sobre el inicio de "ARGENTINA"
            c["CHL"] = new PointF(0.53f, 0.68f); // Sobre "CHILE"
        }

        private void ConfigurarPantallaYMapa()
        {
            if (this.panelDashboard == null) return;

            this.panelDashboard.Visible = true;
            this.panelDashboard.Dock = DockStyle.Fill;
            this.panelDashboard.BackColor = Color.White;

            // --- DISEÑO DE PANELES ---
            int leftX = 30;
            lblPais.Location = new Point(leftX, 30);
            lblTesoro.Location = new Point(leftX, 80);
            lblPoblacion.Location = new Point(leftX, 110);
            lblFelicidad.Location = new Point(leftX, 140);
            lblProduccion.Location = new Point(leftX, 170);

            if (picMapaMain == null) picMapaMain = new PictureBox();
            picMapaMain.Size = new Size(650, 600);
            picMapaMain.Location = new Point(280, 20);
            picMapaMain.BackColor = Color.White;
            picMapaMain.BorderStyle = BorderStyle.FixedSingle;
            picMapaMain.Visible = true;

            // CARGAR IMAGEN DE FONDO (RECUERDA TENER EL ARCHIVO EN LA CARPETA PROPERTIES)
            try
            {
                string imgName = "Mapa de Latinoamérica (América Latina) - Mapa de América.jfif";
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] rutas = {
                    System.IO.Path.Combine(baseDir, "Properties", imgName),
                    System.IO.Path.Combine(baseDir, imgName),
                    System.IO.Path.Combine(Application.StartupPath, "..", "..", "Properties", imgName),
                    System.IO.Path.Combine(Application.StartupPath, "..", "..", imgName)
                };
                foreach (string r in rutas)
                {
                    if (System.IO.File.Exists(r))
                    {
                        picMapaMain.BackgroundImage = Image.FromFile(r);
                        picMapaMain.BackgroundImageLayout = ImageLayout.Stretch;
                        break;
                    }
                }
            }
            catch { }

            if (!this.panelDashboard.Controls.Contains(picMapaMain))
                this.panelDashboard.Controls.Add(picMapaMain);

            picMapaMain.Paint += PicMapa_Paint;
            picMapaMain.MouseClick += PicMapa_MouseClick;

            int rightX = 950;
            listDecisiones.Location = new Point(rightX, 50);
            listDecisiones.Size = new Size(250, 450);
            btnAplicarDecision.Location = new Point(rightX, 520);
            btnAplicarDecision.Size = new Size(250, 40);

            ListadeEventoFuturos.Location = new Point(leftX, 630);
            listFEL.Location = new Point(leftX, 650);
            listFEL.Size = new Size(300, 120);

            btnAvanzarTurno.Location = new Point(480, 650);
            btnAvanzarTurno.Size = new Size(220, 60);

            btnVolverMenu.Location = new Point(1000, 750);

            foreach (Control c in panelDashboard.Controls)
            {
                if (c is Label) c.ForeColor = Color.Black;
                c.BringToFront();
            }
            picMapaMain.SendToBack();
        }

        public void ActualizarTodo()
        {
            if (_partida == null) return;
            lblPais.Text = $"ESTADO: {_partida.PaisSeleccionado} (Turno: {_partida.TurnoActual})";
            lblTesoro.Text = $"TESORO: $15,200";
            lblPoblacion.Text = $"POBLACIÓN: 5.2M";
            lblFelicidad.Text = $"FELICIDAD: 82%";
            lblProduccion.Text = $"PRODUCCIÓN: 125 pts";

            listDecisiones.Items.Clear();
            listDecisiones.Items.Add("Plan de Vivienda Pública");
            listDecisiones.Items.Add("Aranceles a la Importación");
            listDecisiones.Items.Add("Inversión en Ciberdefensa");

            listFEL.Items.Clear();
            listFEL.Items.Add($"> Turno {_partida.TurnoActual + 1}: Monitoreo de fronteras");

            if (picMapaMain != null) picMapaMain.Invalidate();
        }

        private void PicMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // --- RECUADROS (CUADRÍCULA) ---
            using (Pen p = new Pen(Color.FromArgb(100, Color.LightGray), 1))
            {
                for (int i = 0; i < picMapaMain.Width; i += 40) g.DrawLine(p, i, 0, i, picMapaMain.Height);
                for (int i = 0; i < picMapaMain.Height; i += 40) g.DrawLine(p, 0, i, picMapaMain.Width, i);
            }

            _markerBounds.Clear();
            foreach (var t in _partida.Mapa.Territorios.Values)
            {
                if (_partida.Mapa.CoordenadasNormalized.TryGetValue(t.Id, out var norm))
                {
                    int x = (int)(norm.X * picMapaMain.Width);
                    int y = (int)(norm.Y * picMapaMain.Height);

                    Color colorPunto = (t.DuenoId == 1) ? Color.LimeGreen : Color.Gray;
                    if (t.Id == _partida.PaisSeleccionado) colorPunto = Color.DodgerBlue;

                    int tam = (t.Id == _selectedTerritorioId) ? 20 : 14;
                    Rectangle rect = new Rectangle(x - tam / 2, y - tam / 2, tam, tam);

                    g.DrawEllipse(new Pen(Color.White, 2), rect);
                    using (SolidBrush b = new SolidBrush(colorPunto)) g.FillEllipse(b, rect);
                    g.DrawEllipse(Pens.Black, rect);

                    // ETIQUETAS CON FONDO BLANCO
                    string label = t.Id;
                    Font f = new Font("Arial", 8, FontStyle.Bold);
                    Size ts = TextRenderer.MeasureText(label, f);
                    g.FillRectangle(Brushes.White, x + 10, y - 5, ts.Width, ts.Height);
                    g.DrawString(label, f, Brushes.Black, x + 10, y - 5);

                    _markerBounds[t.Id] = rect;
                }
            }
        }

        private void PicMapa_MouseClick(object sender, MouseEventArgs e)
        {
            var hit = _markerBounds.FirstOrDefault(kv => kv.Value.Contains(e.Location));
            if (hit.Key != null)
            {
                _selectedTerritorioId = hit.Key;
                var info = _partida.Mapa.Territorios[_selectedTerritorioId];
                MessageBox.Show($"{info.Nombre}\nTropas: {info.Tropas}");
                picMapaMain.Invalidate();
            }
        }

        private void btnAvanzarTurno_Click(object sender, EventArgs e)
        {
            _partida.AplicarFinDeTurno();
            ActualizarTodo();
            MessageBox.Show($"¡Iniciando Turno: {_partida.TurnoActual}!");
        }

        private void btnAplicarDecision_MouseClick(object sender, MouseEventArgs e)
        {
            if (listDecisiones.SelectedItem != null)
            {
                MessageBox.Show("Implementando: " + listDecisiones.SelectedItem.ToString());
                ActualizarTodo();
            }
            else
            {
                MessageBox.Show("Selecciona una política de la lista primero.");
            }
        }

        private void btnVolverMenu_Click(object sender, EventArgs e) { this.Close(); }
        private void btnNuevaPartida_Click(object sender, EventArgs e) { }
        private void btnSalir_Click(object sender, EventArgs e) { }
        private void listDecisiones_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}