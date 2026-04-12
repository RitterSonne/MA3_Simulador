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

        // New buttons for actions
        private Button btnAccionesMilitares;
        private Button btnAccionesEconomicas;
        private Button btnInfraestructura;

        public FormGame(Partida partida)
        {
            InitializeComponent();
            _partida = partida;

            CalibrarPuntosMapa();
            _partida.OnAlertaUI += MostrarAlerta;
            CargarDecisiones();

            ActualizarDashboard();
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

            // Create military and economic action buttons if not present
            if (btnAccionesMilitares == null)
            {
                btnAccionesMilitares = new Button();
                btnAccionesMilitares.Text = "Acciones Militares";
                btnAccionesMilitares.Size = new Size(200, 40);
                btnAccionesMilitares.Location = new Point(480, 560);
                btnAccionesMilitares.Click += btnAccionesMilitares_Click;
                this.panelDashboard.Controls.Add(btnAccionesMilitares);
            }

            if (btnAccionesEconomicas == null)
            {
                btnAccionesEconomicas = new Button();
                btnAccionesEconomicas.Text = "Acciones Económicas";
                btnAccionesEconomicas.Size = new Size(200, 40);
                btnAccionesEconomicas.Location = new Point(700, 560);
                btnAccionesEconomicas.Click += btnAccionesEconomicas_Click;
                this.panelDashboard.Controls.Add(btnAccionesEconomicas);
            }

            // Infraestructura button
            if (btnInfraestructura == null)
            {
                btnInfraestructura = new Button();
                btnInfraestructura.Text = "Infraestructura";
                btnInfraestructura.Size = new Size(200, 40);
                btnInfraestructura.Location = new Point(920, 560);
                btnInfraestructura.Click += btnInfraestructura_Click;
                this.panelDashboard.Controls.Add(btnInfraestructura);
            }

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
            lblTesoro.Text = $"TESORO: ${_partida.Economia.TesoroNacional:N0}";

            
            if (_partida.PaisActual != null && _partida.PaisActual.Poblacion != null)
            {
                lblPoblacion.Text = $"POBLACIÓN: {_partida.PaisActual.Poblacion.TotalHabitantes:N0}";
                lblFelicidad.Text = $"FELICIDAD: {_partida.PaisActual.Poblacion.IndiceFelicidad:F0}%";
            }
            else
            {
                lblPoblacion.Text = "POBLACIÓN: ---";
                lblFelicidad.Text = "FELICIDAD: ---";
            }

            lblProduccion.Text = $"PIB: {_partida.Economia.Pib:N0}";

            listFEL.Items.Clear();
            listFEL.Items.Add($"> Turno {_partida.TurnoActual + 1}: Monitoreo de fronteras");

            if (picMapaMain != null) picMapaMain.Invalidate();
        }

        private void CargarDecisiones()
        {
            listDecisiones.Items.Clear();
            listDecisiones.Items.Add("Plan de Vivienda Pública");
            listDecisiones.Items.Add("Aranceles a la Importación");
            listDecisiones.Items.Add("Inversión en Ciberdefensa");
            listDecisiones.Items.Add(" Construir Hospital ($2000, 15 Ticks) -> +Salud");
            listDecisiones.Items.Add(" Construir Fábrica ($3000, 20 Ticks) -> +Producción");
            listDecisiones.Items.Add(" Construir Cuartel ($1500, 10 Ticks) -> +Tropas Máximas");
            listDecisiones.Items.Add(" Reforma Educativa ($1000, 5 Ticks) -> +Educación");
        }

        private void PicMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

           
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

        private void ActualizarDashboard()
        {
            // Actualizar Labels
            lblPais.Text = $"País: {_partida.PaisSeleccionado} | Turno/Tick: {_partida.Motor.RelojSimulacion}";
            lblTesoro.Text = $"Tesoro: ${_partida.Economia.TesoroNacional:N2}";
            lblPoblacion.Text = $"Población: {_partida.PaisActual.Poblacion.TotalHabitantes:N0}";
            lblFelicidad.Text = $"Felicidad: {_partida.PaisActual.Poblacion.IndiceFelicidad}";
            lblProduccion.Text = $"Prod. Industrial: {_partida.Economia.CapacidadProduccion}";

            // Actualizar la ListBox de la FEL (Muy importante para la nota de la materia de simulación)
            listFEL.Items.Clear();
            var eventosFuturos = _partida.Motor.ObtenerFEL();
            foreach (var ev in eventosFuturos)
            {
                listFEL.Items.Add($"[Tick {ev.TiempoEjecucion}] {ev.NombreEvento} (Prioridad: {ev.Prioridad})");
            }
        }

        // Este método reacciona a los eventos internos generados por el simulador
        private void MostrarAlerta(string titulo, string descripcion)
        {
            // Puedes usar el FormEvent que ya tienes, o un simple MessageBox
            MessageBox.Show(descripcion, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAvanzarTurno_Click(object sender, EventArgs e)
        {
            var resumen = _partida.AplicarFinDeTurno();
            int tiempoDestino = _partida.Motor.RelojSimulacion + 30;

            // Procesar todos los eventos de la FEL hasta el tiempo destino
            _partida.Motor.ProcesarEventosHasta(tiempoDestino);

            // Actualizar la vista (usar el método que muestra TESORO y PIB)
            ActualizarTodo();

            // Mostrar resumen de acciones/economía
            using (var dlg = new FormTurnSummary(resumen))
            {
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ShowDialog(this);
            }

            // Validar condiciones de derrota
            if (_partida.PaisActual != null && _partida.PaisActual.IndiceEstabilidad <= 0)
            {
                MessageBox.Show("GOLPE DE ESTADO - Fin de la partida", "Derrota");
                this.Close();
            }
        }

        private void btnAplicarDecision_MouseClick(object sender, MouseEventArgs e)
        {

            string seleccion = listDecisiones.SelectedItem.ToString();
            if (listDecisiones.SelectedItem != null)
            {
                string decision = listDecisiones.SelectedItem.ToString();
                if (decision == "Invertir en salud")
                {
                    // Tarda 15 ticks en construirse (medio turno)
                    _partida.IniciarConstruccion("Hospital General", "Hospital", 15, 2000f);
                }
                else if (decision == "Promover exportaciones")
                {
                    _partida.IniciarConstruccion("Zona Industrial", "Fabrica", 20, 3000f);
                }
                else if(seleccion.Contains("Hospital"))
    {
                    _partida.IniciarConstruccion("Hospital General", "Hospital", 15, 2000f);
                }
                 else if (seleccion.Contains("Fábrica"))
                {
                    _partida.IniciarConstruccion("Zona Industrial", "Fabrica", 20, 3000f);
                }
                else if (seleccion.Contains("Cuartel"))
                {
                    _partida.IniciarConstruccion("Base Militar", "Cuartel", 10, 1500f);
                }
                else if (seleccion.Contains("Educación"))
                {
                    _partida.IniciarConstruccion("Campaña de Educación", "Escuela", 5, 1000f);
                }
                ActualizarDashboard(); // Para que aparezca inmediatamente en la FEL
            }
        }

        // Open military actions dialog
        private void btnAccionesMilitares_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormMilitar(_partida))
            {
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ShowDialog(this);
            }
            ActualizarTodo();
        }

        // Open economic actions dialog
        private void btnAccionesEconomicas_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormEconomia(_partida))
            {
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ShowDialog(this);
            }
            ActualizarTodo();
        }

        // Open infrastructure dialog
        private void btnInfraestructura_Click(object sender, EventArgs e)
        {
            using (var dlg = new FormInfraestructura(_partida))
            {
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ShowDialog(this);
            }
            ActualizarTodo();
        }

        private void btnVolverMenu_Click(object sender, EventArgs e) { this.Close(); }
        private void btnNuevaPartida_Click(object sender, EventArgs e) { }
        private void btnSalir_Click(object sender, EventArgs e) { }
        private void listDecisiones_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}