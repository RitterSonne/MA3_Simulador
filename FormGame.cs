using MA3_Simulador.Models;
using MA3_Simulador.Simulacion;
using System;
using System.Linq;
using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class FormGame : Form
    {
        private int _currentTurn;
        private int _totalTurns;
        private string _playerName;
        private string _difficulty;
        private readonly Partida _partida;
        private Random _rnd = new Random();
        private MotorEventos _motor;
        private Models.Pais _miPais;


        public FormGame(Partida partida)
        {
            InitializeComponent();
            _partida = partida ?? throw new ArgumentNullException(nameof(partida));
            _miPais = new Models.Pais(_partida.NombreJugador);
            _motor = new MotorEventos();
            _playerName = _partida.NombreJugador;
            _difficulty = _partida.Dificultad;
            _totalTurns = _partida.TurnosMaximos;
            _currentTurn = _partida.TurnoActual;
            this.Load += FormGame_Load;
           
            _hoveredTerritorioId = null;
            _selectedTerritorioId = null;
            _dragging = false;
           
            if (toolTip1 == null) toolTip1 = new ToolTip();
        }

       
        private string _hoveredTerritorioId;
        private string _selectedTerritorioId;
        private bool _dragging;
        private ToolTip toolTip1;

        private void RefrescarEstadoMapa()
        {
            try
            {
                if (this.tblMapa == null || this.lstResumenMapa == null || _partida == null) return;
               
                this.lstResumenMapa.Items.Clear();
                foreach (var line in _partida.Mapa.LineasResumenOrdenadas())
                {
                    this.lstResumenMapa.Items.Add(line);
                }

                
                int territoriosJugador = _partida.Mapa.ContarTerritoriosPorDueno(Partida.DuenoJugador);
                int tropasJugador = _partida.Mapa.TropasTotalesPorDueno(Partida.DuenoJugador);
               
                if (this.lblPlayerTerritories != null)
                    this.lblPlayerTerritories.Text = $"Territorios: {territoriosJugador}";
                if (this.lblPlayerTroops != null)
                    this.lblPlayerTroops.Text = $"Tropas: {tropasJugador}";

              
                if (this.picMapaMain != null)
                    this.picMapaMain.Invalidate();
            }
            catch
            {
             
            }
        }

        private void FormGame_Load(object sender, EventArgs e)
        {
            if (this.panelMenu != null) this.panelMenu.Visible = false;
            if (this.panelDashboard != null) this.panelDashboard.Visible = true;

           
            if (this.listDecisiones != null)
            {
                listDecisiones.Items.Clear();
                listDecisiones.Items.Add(" Subir impuestos corporativos");
                listDecisiones.Items.Add(" Aumentar presupuesto de salud");
                listDecisiones.Items.Add(" Reducir el gasto militar");
                listDecisiones.Items.Add(" Promover exportaciones agrícolas");
            }

            _miPais = new Models.Pais(_partida.NombreJugador);
            _motor = new MotorEventos();

            _motor.PlanificarEvento(new EventoSimulacion(
        tiempo: _motor.RelojSimulacion + 10,
    prioridad: 3,
        tipo: "ECON",
        nombre: "Recaudación Mensual",
        accion: EventoActualizacionEconomica, 
        ciclico: true,
        intervalo: 30
    ));

            _motor.PlanificarEvento(new EventoSimulacion(
       tiempo: _motor.RelojSimulacion + 10,
       prioridad: 5,
       tipo: "CRISIS",
       nombre: "Evaluar Desastres Aleatorios",
       accion: GenerarEventoAleatorio,
       ciclico: true,
       intervalo: 10
   ));

           
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

          
            Button btnAbrirMapa = new Button();
            btnAbrirMapa.Text = " Abrir Mapa Militar";
            btnAbrirMapa.Location = new System.Drawing.Point(30, 200); 
            btnAbrirMapa.Size = new System.Drawing.Size(200, 40);
            btnAbrirMapa.Font = new System.Drawing.Font("Segoe UI", 12F);
            btnAbrirMapa.Click += btnMapa_Click; 

            Button btnAbrirEvento = new Button();
            btnAbrirEvento.Text = " Ver Evento Aleatorio";
            btnAbrirEvento.Location = new System.Drawing.Point(30, 260);
            btnAbrirEvento.Size = new System.Drawing.Size(250, 40);
            btnAbrirEvento.Font = new System.Drawing.Font("Segoe UI", 12F);
            btnAbrirEvento.Click += btnOpenCurrentEvent_Click;

            
            if (this.panelDashboard != null)
            {
                this.panelDashboard.Controls.Add(btnAbrirMapa);
                this.panelDashboard.Controls.Add(btnAbrirEvento);
            }

          
            CargarDecisionesDummy();
            ActualizarDashboard();
            RefrescarEstadoMapa();
        }


        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!_motor.JuegoActivo) return;

            var eventoEjecutado = _motor.SiguienteTick();

           
            if (_miPais.IndiceEstabilidad <= 0)
            {
                MessageBox.Show("GOLPE DE ESTADO - Fin de la partida");
                _motor.JuegoActivo = false;
                gameTimer.Stop();
                return;
            }

            if (_miPais.Economia.TesoroNacional < -1000000)
            {
                MessageBox.Show("BANCARROTA NACIONAL - El país ha colapsado");
                _motor.JuegoActivo = false;
                gameTimer.Stop();
                return;
            }

            ActualizarInterfaz();
        }

        private void EventoActualizacionEconomica()
        {
            
            float ingresos = _miPais.Poblacion.TotalHabitantes * _miPais.Economia.TasaImpuestos;

           
            float gastos = _miPais.Milicia.CantidadTropas * _miPais.Milicia.CostoMantenimiento;

           
            _miPais.Economia.TesoroNacional += (ingresos - gastos);

           
            if (_miPais.Economia.TesoroNacional < 0)
            {
                
                _miPais.Poblacion.IndiceFelicidad -= 10f;
                _miPais.IndiceEstabilidad -= 5f;

               
                if (_miPais.IndiceEstabilidad < 20)
                {
                    rtbNews.AppendText("¡ADVERTENCIA! Riesgo de revolución alto.\n");
                }
            }

           
            if (_miPais.Poblacion.IndiceFelicidad < 30)
            {
                _miPais.Economia.Pib *= 0.95f; 
            }
        }

       
        private void CambiarVelocidad(float factor)
        {
            
            gameTimer.Interval = (int)(1000 / factor);
        }
        private void GenerarEventoAleatorio()
        {
            Random rnd = new Random();
            int r = rnd.Next(0, 100);

            
            float probPandemia = 5 + (100 - _miPais.Poblacion.NivelSalud) * 0.2f;
            float probGolpe = _miPais.IndiceEstabilidad < 20 ? 30 : 5; 

            if (r < probPandemia && _miPais.Poblacion.NivelSalud < 40)
            {
                rtbNews.AppendText("¡ALERTA! Pandemia detectada.\n");
                _miPais.Poblacion.IndiceFelicidad -= 20;
                _miPais.Economia.TesoroNacional -= 5000;

                
                _motor.PlanificarEvento(new EventoSimulacion(
                    tiempo: _motor.RelojSimulacion + 60, 
                    prioridad: 1,
                    tipo: "CRISIS_END",
                    nombre: "Fin de Pandemia",
                    accion: () => { },
                    ciclico: false,
                    intervalo: 0
                ));
            }
            else if (_miPais.IndiceEstabilidad <= 0 && r < 50)
            {
              
                MessageBox.Show("GOLPE DE ESTADO - Fin de la partida");
                _motor.JuegoActivo = false;
            }
        }

        private void ActualizarInterfaz()
        {
           
            if (_motor == null || _miPais == null) return;

            if (lblTurnDate != null)
                lblTurnDate.Text = $"Tick de reloj: {_motor.RelojSimulacion}";

            if (lblTesoro != null)
                lblTesoro.Text = $"Tesoro: ${_miPais.Economia.TesoroNacional:N0}";

            if (lblPoblacion != null)
                lblPoblacion.Text = $"Población: {_miPais.Poblacion.TotalHabitantes:N0}";

            if (lblFelicidad != null)
                lblFelicidad.Text = $"Felicidad: {_miPais.Poblacion.IndiceFelicidad}%";

            
            if (listFEL != null && _motor != null)
            {
                listFEL.Items.Clear();
                foreach (var ev in _motor.ObtenerFEL().Take(5))
                {
                    listFEL.Items.Add($"T:{ev.TiempoEjecucion} | {ev.TipoEvento}: {ev.NombreEvento}");
                }
            }
        }
        private void picMapaMain_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                var g = e.Graphics;
                if (_partida == null || _partida.Mapa == null) return;

               
                int w = this.picMapaMain.ClientSize.Width;
                int h = this.picMapaMain.ClientSize.Height;
                if (w <= 0 || h <= 0) return;

                System.Drawing.Rectangle imgRect = GetImageDrawRectangle(this.picMapaMain);

                foreach (var t in _partida.Mapa.Territorios.Values)
                {
                    System.Drawing.PointF norm;
                    if (_partida.Mapa.CoordenadasNormalized != null && _partida.Mapa.CoordenadasNormalized.TryGetValue(t.Id, out norm))
                    {
                        int x = imgRect.Left + (int)(norm.X * imgRect.Width);
                        int y = imgRect.Top + (int)(norm.Y * imgRect.Height);

                      
                        System.Drawing.Color color = t.DuenoId == Partida.DuenoJugador ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Red;
                        using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(200, color)))
                        using (var pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1))
                        {
                            int size = 8 + Math.Min(24, Math.Max(4, t.Tropas));
                            var rect = new System.Drawing.Rectangle(x - size / 2, y - size / 2, size, size);
                            g.FillEllipse(brush, rect);
                            g.DrawEllipse(pen, rect);
                           
                            if (_selectedTerritorioId != null && string.Equals(_selectedTerritorioId, t.Id, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var selPen = new System.Drawing.Pen(System.Drawing.Color.Yellow, 2))
                                {
                                    g.DrawEllipse(selPen, rect);
                                }
                            }
                          
                            _lastMarkerBounds[t.Id] = rect;
                        }
                    }
                }
            }
            catch
            {
               
            }
        }

        private readonly System.Collections.Generic.Dictionary<string, System.Drawing.Rectangle> _lastMarkerBounds = new System.Collections.Generic.Dictionary<string, System.Drawing.Rectangle>(StringComparer.OrdinalIgnoreCase);

        private void picMapaMain_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
                if (toolTip1 == null) toolTip1 = new ToolTip();
                if (this.picMapaMain == null || _partida == null || _partida.Mapa == null) return;
              
                if (_dragging && _selectedTerritorioId != null)
                {
                    var imgRect = GetImageDrawRectangle(this.picMapaMain);
                    if (imgRect.Width > 0 && imgRect.Height > 0)
                    {
                        float nx = (e.X - imgRect.Left) / (float)imgRect.Width;
                        float ny = (e.Y - imgRect.Top) / (float)imgRect.Height;
                        nx = Math.Max(0f, Math.Min(1f, nx));
                        ny = Math.Max(0f, Math.Min(1f, ny));
                        _partida.Mapa.CoordenadasNormalized[_selectedTerritorioId] = new System.Drawing.PointF(nx, ny);
                        this.picMapaMain.Invalidate();
                        stsLastAction.Text = $"Edit coords: {_selectedTerritorioId} = {nx:F2},{ny:F2}";
                        return;
                    }
                }

                
                string hit = null;
                foreach (var kv in _lastMarkerBounds)
                {
                    if (kv.Value.Contains(e.Location)) { hit = kv.Key; break; }
                }
                if (hit != _hoveredTerritorioId)
                {
                    _hoveredTerritorioId = hit;
                    if (hit != null && _partida.Mapa.Territorios.TryGetValue(hit, out var t))
                    {
                        picMapaMain.Cursor = Cursors.Hand;
                        var tip = $"{t.Nombre} ({t.Id}) - Tropas: {t.Tropas} - Dueño: {_partida.Mapa.NombreDueno(t.DuenoId)}";
                        toolTip1.SetToolTip(this.picMapaMain, tip);
                    }
                    else
                    {
                        picMapaMain.Cursor = Cursors.Default;
                        toolTip1.SetToolTip(this.picMapaMain, string.Empty);
                    }
                }
            }
            catch
            {
            }
        }

        private void picMapaMain_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
                
                if (_hoveredTerritorioId != null && string.Equals(_hoveredTerritorioId, _selectedTerritorioId, StringComparison.OrdinalIgnoreCase))
                {
                    _dragging = true;
                }
            }
            catch { }
        }

        private void picMapaMain_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            _dragging = false;
        }

        private void picMapaMain_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
               
                if (_hoveredTerritorioId != null)
                {
                    _selectedTerritorioId = _hoveredTerritorioId;
                    stsLastAction.Text = $"Seleccionado: {_selectedTerritorioId}";
                    this.picMapaMain.Invalidate();
                }
                else
                {
                    _selectedTerritorioId = null;
                    this.picMapaMain.Invalidate();
                }
            }
            catch { }
        }

        
        private System.Drawing.Rectangle GetImageDrawRectangle(PictureBox pb)
        {
            if (pb == null || pb.Image == null) return new System.Drawing.Rectangle(0, 0, pb.ClientSize.Width, pb.ClientSize.Height);

            var img = pb.Image;
            float imageRatio = (float)img.Width / img.Height;
            float boxRatio = (float)pb.ClientSize.Width / pb.ClientSize.Height;

            if (imageRatio > boxRatio)
            {
                
                int drawWidth = pb.ClientSize.Width;
                int drawHeight = (int)(drawWidth / imageRatio);
                int top = (pb.ClientSize.Height - drawHeight) / 2;
                return new System.Drawing.Rectangle(0, top, drawWidth, drawHeight);
            }
            else
            {
              
                int drawHeight = pb.ClientSize.Height;
                int drawWidth = (int)(drawHeight * imageRatio);
                int left = (pb.ClientSize.Width - drawWidth) / 2;
                return new System.Drawing.Rectangle(left, 0, drawWidth, drawHeight);
            }
        }

      
        private void SetSafeSplitterDistance(SplitContainer sc, double ratio)
        {
            if (sc == null)
                return;

           
            int dimension = sc.Orientation == Orientation.Vertical ? sc.Width : sc.Height;
            int usable = Math.Max(1, dimension - sc.SplitterWidth);

            int desired = (int)Math.Round(usable * ratio);
            int min = sc.Panel1MinSize;
            int max = usable - sc.Panel2MinSize;

            if (max < min)
            {
                
                return;
            }

            int dist = Clamp(desired, min, max);
            try
            {
                sc.SplitterDistance = dist;
            }
            catch
            {
               
            }
        }

        private int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Simulador de Gobierno - UI demo");
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No implementado");
        }

        private void mnuLoad_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No implementado");
        }

        private void mnuBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMapa_Click(object sender, EventArgs e)
        {
            using (var fm = new FormMapa(_partida))
            {
                fm.ShowDialog(this);
            }
            RefrescarEstadoMapa();
        }

        private void btnNextTurn_Click(object sender, EventArgs e)
        {
          
            var log = _partida.AplicarFinDeTurno();
          
            if (log != null && log.Count > 0)
            {
                var msg = string.Join("\n", log);
                MessageBox.Show(msg, "Resultados del turno");
            }
            using (var summary = new FormTurnSummary())
            {
                summary.ShowDialog(this);
            }
           
            _currentTurn = _partida.TurnoActual;
            ActualizarDashboard();
            RefrescarEstadoMapa();
        }

        private void btnApplyPolicy_Click(object sender, EventArgs e)
        {
            string policyName = GetSelectedPolicyName();
            if (!string.IsNullOrEmpty(policyName))
            {
                if (rtbNews != null) rtbNews.AppendText($"Aplicada decisión: {policyName}\n");
                if (stsLastAction != null) stsLastAction.Text = $"Aplicada decisión: {policyName}";
            }
        }

        private void btnRemovePolicy_Click(object sender, EventArgs e)
        {
            MessageBox.Show("No implementado");
        }

        private void btnOpenCurrentEvent_Click(object sender, EventArgs e)
        {
            using (var evt = new FormEvent())
            {
                if (evt.ShowDialog(this) == DialogResult.OK)
                {
                    var choice = evt.SelectedChoice ?? "(sin elección)";
                    if (rtbNews != null) rtbNews.AppendText($"Evento resuelto: opción elegida {choice}\n");
                    if (stsLastAction != null) stsLastAction.Text = $"Evento: elección {choice}";
                }
            }
        }

        private void gridPolicies_SelectionChanged(object sender, EventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid != null && grid.SelectedRows.Count > 0)
            {
                var row = grid.SelectedRows[0];
                if (txtPolicyDetails != null)
                {
                    var name = row.Cells["colName"].Value;
                    var cost = row.Cells["colCost"].Value;
                    var impact = row.Cells["colImpact"].Value;
                    var desc = row.Cells["colDescription"].Value;
                    txtPolicyDetails.Text = "Decisión: " + name + "\r\nCoste: " + cost + "\r\nImpacto: " + impact + "\r\nDescripción: " + desc;
                }
            }
        }

        private string GetSelectedPolicyName()
        {
            DataGridView grid = null;
            switch (tabPolicies?.SelectedTab?.Name)
            {
                case "tabEconomy": grid = gridEconomyPolicies; break;
                case "tabSocial": grid = gridSocialPolicies; break;
                case "tabSecurity": grid = gridSecurityPolicies; break;
                case "tabForeign": grid = gridForeignPolicies; break;
            }
            if (grid != null && grid.SelectedRows.Count > 0)
                return grid.SelectedRows[0].Cells["colName"].Value?.ToString();
            return null;
        }

        private void CargarDecisionesDummy()
        {
            listDecisiones.Items.Clear();

           
            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Subir impuestos 5%",
                Tipo = "ECON",
                Costo = 0,
                Descripcion = "Aumenta recaudación pero reduce felicidad",
                Accion = () => {
                    _miPais.Economia.TasaImpuestos += 0.05f;
                    _miPais.Poblacion.IndiceFelicidad -= 10;
                    rtbNews.AppendText($"[ECON] Impuestos subidos al {_miPais.Economia.TasaImpuestos:P0}. La gente no está contenta.\n");
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Invertir en Infraestructura ($5000)",
                Tipo = "ECON",
                Costo = 5000,
                Descripcion = "Aumenta capacidad de producción",
                Accion = () => {
                    if (_miPais.Economia.TesoroNacional >= 5000)
                    {
                        _miPais.Economia.TesoroNacional -= 5000;
                        _miPais.Economia.CapacidadProduccion += 50; 

                       
                        _motor.PlanificarEvento(new EventoSimulacion(
                            tiempo: _motor.RelojSimulacion + 15,
                            prioridad: 2,
                            tipo: "CONST",
                            nombre: "Infraestructura completada",
                            accion: () => {
                                _miPais.Economia.CapacidadProduccion += 50;
                                rtbNews.AppendText("[CONST] Proyecto de infraestructura completado. Producción +50\n");
                            },
                            ciclico: false,
                            intervalo: 0
                        ));

                        rtbNews.AppendText("[ECON] Inversión en infraestructura iniciada. Terminará en 15 ticks.\n");
                    }
                    else
                    {
                        MessageBox.Show("Fondos insuficientes");
                    }
                }
            });

            
            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Aumentar presupuesto de Salud ($2000)",
                Tipo = "SOC",
                Costo = 2000,
                Accion = () => {
                    if (_miPais.Economia.TesoroNacional >= 2000)
                    {
                        _miPais.Economia.TesoroNacional -= 2000;
                        _miPais.Poblacion.NivelSalud += 5;
                        _miPais.Poblacion.IndiceFelicidad += 5;
                        rtbNews.AppendText("[SOC] Inversión en salud realizada. Nivel de salud y felicidad aumentados.\n");
                    }
                    else
                    {
                        MessageBox.Show("Fondos insuficientes");
                    }
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Reforma Educativa ($3000)",
                Tipo = "SOC",
                Costo = 3000,
                Accion = () => {
                    if (_miPais.Economia.TesoroNacional >= 3000)
                    {
                        _miPais.Economia.TesoroNacional -= 3000;
                        _miPais.Poblacion.NivelEducacion += 10;
                        rtbNews.AppendText("[SOC] Reforma educativa implementada. Nivel educativo +10.\n");
                    }
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Reclutar 1000 tropas",
                Tipo = "MIL",
                Costo = 1000 * _miPais.Milicia.CostoMantenimiento,
                Accion = () => {
                    float costoTotal = 1000 * _miPais.Milicia.CostoMantenimiento;
                    if (_miPais.Economia.TesoroNacional >= costoTotal)
                    {
                        _miPais.Milicia.CantidadTropas += 1000;
                        _miPais.Poblacion.TotalHabitantes -= 1000;
                        _miPais.Economia.TesoroNacional -= costoTotal;
                        rtbNews.AppendText("[MIL] 1000 nuevas tropas reclutadas.\n");
                    }
                    else
                    {
                        MessageBox.Show("Fondos insuficientes para reclutar");
                    }
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Entrenar tropas ($1500)",
                Tipo = "MIL",
                Costo = 1500,
                Accion = () => {
                    if (_miPais.Economia.TesoroNacional >= 1500)
                    {
                        _miPais.Economia.TesoroNacional -= 1500;

                        
                        _motor.PlanificarEvento(new EventoSimulacion(
                            tiempo: _motor.RelojSimulacion + 10,
                            prioridad:3,
                            tipo: "MIL",
                            nombre: "Entrenamiento finalizado",
                            accion: () => {
                                _miPais.Milicia.PoderFuego += 0.2f;
                                rtbNews.AppendText("[MIL] Entrenamiento completado. Poder de fuego +0.2\n");
                            },
                            ciclico: false,
                            intervalo: 0
                        ));

                        rtbNews.AppendText("[MIL] Entrenamiento iniciado. Finalizará en 10 ticks.\n");
                    }
                }
            });

            
            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Ayuda Humanitaria a vecino ($1000)",
                Tipo = "DIPLO",
                Costo = 1000,
                Accion = () => {
                    if (_miPais.Economia.TesoroNacional >= 1000)
                    {
                        _miPais.Economia.TesoroNacional -= 1000;
                       
                        rtbNews.AppendText("[DIPLO] Ayuda humanitaria enviada. Reputación mejorada.\n");
                    }
                }
            });
        }

        private void InicializarPaisJugador()
        {
           
            string paisInicial = _partida.PaisSeleccionado; 

            
            if (_partida.Mapa.Territorios.ContainsKey(paisInicial))
            {
                _partida.Mapa.Territorios[paisInicial].DuenoId = Partida.DuenoJugador;
                _partida.Mapa.Territorios[paisInicial].Tropas = 10;

               
                switch (paisInicial)
                {
                    case "BRA":
                        _miPais.Poblacion.TotalHabitantes = 210000000;
                        _miPais.Economia.Recursos["Petróleo"] = 50;
                        break;
                    case "ARG":
                        _miPais.Poblacion.TotalHabitantes = 45000000;
                        _miPais.Economia.Recursos["Agricultura"] = 200;
                        break;
                      
                }
            }
        }
       

        public class DecisionItem
        {
            public string Nombre { get; set; }
            public string Tipo { get; set; }  
            public Action Accion { get; set; } 
            public string Descripcion { get; set; }
            public float Costo { get; set; }

            public override string ToString() => $"[{Tipo}] {Nombre}";
        }

        private void ActualizarDashboard()
        {
            if (lblTurnDate != null) lblTurnDate.Text = $"Turno {_currentTurn} / Ene 2026";
            if (lblApproval != null) lblApproval.Text = $"Aprobación: {_rnd.Next(30, 70)}%";
            if (lblBudget != null) lblBudget.Text = $"Presupuesto: {_rnd.Next(500, 5000)}";
            if (lblPoliticalCapital != null) lblPoliticalCapital.Text = $"Capital político: {_rnd.Next(5, 20)}";

            if (pbInflation != null) { pbInflation.Value = _rnd.Next(0, 101); if (lblInflationValue != null) lblInflationValue.Text = pbInflation.Value.ToString(); }
            if (pbUnemployment != null) { pbUnemployment.Value = _rnd.Next(0, 101); if (lblUnemploymentValue != null) lblUnemploymentValue.Text = pbUnemployment.Value.ToString(); }
            if (pbGDP != null) { pbGDP.Value = _rnd.Next(0, 101); if (lblGDPValue != null) lblGDPValue.Text = pbGDP.Value.ToString(); }
            if (pbDebt != null) { pbDebt.Value = _rnd.Next(0, 101); if (lblDebtValue != null) lblDebtValue.Text = pbDebt.Value.ToString(); }
            if (pbSecurity != null) { pbSecurity.Value = _rnd.Next(0, 101); if (lblSecurityValue != null) lblSecurityValue.Text = pbSecurity.Value.ToString(); }
            if (pbStability != null) { pbStability.Value = _rnd.Next(0, 101); if (lblStabilityValue != null) lblStabilityValue.Text = pbStability.Value.ToString(); }

            if (lstAlerts != null)
            {
                lstAlerts.Items.Clear();
                lstAlerts.Items.Add("Inflación alta");
                lstAlerts.Items.Add("Huelgas en sector público");
                lstAlerts.Items.Add("Protestas estudiantiles");
            }

            if (stsGameState != null) stsGameState.Text = "Estado: Estable";
            if (stsLastAction != null) stsLastAction.Text = "Listo";

            if (_partida != null)
            {
                if (lblPais != null) lblPais.Text = $"Presidente: {_partida.NombreJugador}";
                if (lblTesoro != null) lblTesoro.Text = $"Dificultad: {_partida.Dificultad}";
                if (lblPoblacion != null) lblPoblacion.Text = $"Turno: {_currentTurn} / {_partida.TurnosMaximos}";
                if (lblFelicidad != null) lblFelicidad.Text = "Estado: Jugando";
            }
        }

        
        private void btnNuevaPartida_Click(object sender, EventArgs e)
        {
            // Open new game dialog
            using (var ng = new FormNewGame())
            {
                if (ng.ShowDialog(this) == DialogResult.OK)
                {
                  
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAvanzarTurno_Click(object sender, EventArgs e)
        {
            btnNextTurn_Click(sender, e);
        }

        private void btnVolverMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAplicarDecision_MouseClick(object sender, MouseEventArgs e)
        {
            if (listDecisiones.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una decisión primero");
                return;
            }

           
            DecisionItem decision = (DecisionItem)listDecisiones.SelectedItem;

           
            decision.Accion();

           
            ActualizarInterfaz();

            
        }

        private void listDecisiones_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    
}

   
