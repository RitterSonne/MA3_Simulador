using MA3_Simulador.Models;
using MA3_Simulador.Simulacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using static MA3_Simulador.Models.Partida;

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
        private int _ticksFelicidadBaja = 0; 
        private int _ticksProsperidad = 0;    
        private const int TicksLimiteFelicidad = 10;  
        private const int TicksVictoriaEconomica = 12; 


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
            _ticksFelicidadBaja = 0;
            _ticksProsperidad = 0;

            _hoveredTerritorioId = null;
            _selectedTerritorioId = null;
            _dragging = false;
           
            if (toolTip1 == null) toolTip1 = new ToolTip();
        }

       
        private string _hoveredTerritorioId;
        private string _selectedTerritorioId;
        private bool _dragging;
        private ToolTip toolTip1;
        private Dictionary<string, bool> _crisisActivas = new Dictionary<string, bool>();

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

            // Avanzar un tick en el motor
            var eventoEjecutado = _motor.SiguienteTick();

            if (eventoEjecutado != null)
            {
                rtbNews.AppendText($"[{_motor.RelojSimulacion}] {eventoEjecutado.NombreEvento}\n");

                // Si es un evento de crisis grave, notificar con color
                if (eventoEjecutado.TipoEvento == "CRISIS")
                {
                    // Podrías cambiar el color del texto o hacer un beep
                    Console.Beep(800, 200); // Sonido de alerta opcional
                }
            }

            // Actualizar la interfaz visual
            ActualizarInterfaz();

            // VERIFICAR CONDICIONES DE FIN (NUEVO - al final de cada tick)
            VerificarCondicionesFinJuego();
        }

        private void EventoActualizacionEconomica()
        {
           
            _miPais.Economia.ExtraerRecursosNaturales();

     
            float ingresosImpuestos = _miPais.Poblacion.TotalHabitantes * _miPais.Economia.TasaImpuestos;
            float produccion = _miPais.Economia.CalcularProduccionReal(_miPais.Poblacion.NivelEducacion, _miPais.IndiceEstabilidad);

           
            float ingresosExportacion = 0;
            foreach (var recurso in _miPais.Economia.Recursos)
            {
               
                if (recurso.Value > 100)
                {
                    float excedente = recurso.Value * 0.1f;
                    ingresosExportacion += excedente * _miPais.Economia.PreciosMercado[recurso.Key] * 0.5f; // 50% del precio de mercado (impuestos/costos)
                    _miPais.Economia.Recursos[recurso.Key] -= (int)excedente;
                }
            }

         
            float gastosMilitares = _miPais.Milicia.CantidadTropas * _miPais.Milicia.CostoMantenimiento;
            float gastosInfraestructura = _miPais.Economia.Edificios.Count(e => e.Estado == "Activo") * 50;

           
            float totalIngresos = ingresosImpuestos + produccion + ingresosExportacion;
            float totalGastos = gastosMilitares + gastosInfraestructura;
            _miPais.Economia.TesoroNacional += (totalIngresos - totalGastos);

            
            if (ingresosExportacion > 0)
                rtbNews.AppendText($"[ECON MENSUAL] Exportaciones: +${ingresosExportacion:N0} | Balance: ${totalIngresos - totalGastos:N0}\n");

            
            if (_miPais.Economia.TesoroNacional < 0)
            {
                _miPais.Poblacion.IndiceFelicidad -= 10;
                _miPais.IndiceEstabilidad -= 5;
            }
        }


        private void CambiarVelocidad(float factor)
        {
            
            gameTimer.Interval = (int)(1000 / factor);
        }
        private void GenerarEventoAleatorio()
        {
            if (_motor.RelojSimulacion % 10 != 0) return;

            DispararCrisisAleatoria();
        }


        private void IniciarConstruccion(string tipo, float costo, int duracionTicks, float beneficio)
        {
            if (_miPais.Economia.TesoroNacional < costo)
            {
                MessageBox.Show("Fondos insuficientes para iniciar construcción");
                return;
            }

            // 1. Descontar dinero inmediatamente
            _miPais.Economia.TesoroNacional -= costo;

            // 2. Crear edificio en estado "En construcción"
            var edificio = new Edificio
            {
                Nombre = $"{tipo} #{_miPais.Economia.Edificios.Count + 1}",
                Tipo = tipo,
                CostoConstruccion = costo,
                TiempoConstruccionTotal = duracionTicks,
                TiempoInicio = _motor.RelojSimulacion,
                Beneficio = beneficio,
                Estado = "En construcción"
            };

            _miPais.Economia.Edificios.Add(edificio);

            // 3. PROGRAMAR EVENTO EN LA FEL (Esto es lo importante para la materia)
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + duracionTicks,
                prioridad: 2,
                tipo: "CONST",
                nombre: $"Finalizar {edificio.Nombre}",
                accion: () => FinalizarConstruccion(edificio),
                ciclico: false,
                intervalo: 0
            ));

            rtbNews.AppendText($"[CONST] Iniciada construcción de {edificio.Nombre}. Terminará en tick {_motor.RelojSimulacion + duracionTicks}\n");
            ActualizarInterfaz();
        }

        private void FinalizarConstruccion(Edificio edificio)
        {
            edificio.Estado = "Activo";

            // Aplicar beneficios según el tipo (PDF página 14 - diagrama de flujo)
            switch (edificio.Tipo)
            {
                case "Fabrica":
                    _miPais.Economia.CapacidadProduccion += edificio.Beneficio;
                    rtbNews.AppendText($"[CONST] {edificio.Nombre} completada. Capacidad de producción +{edificio.Beneficio}\n");
                    break;

                case "Hospital":
                    _miPais.Poblacion.NivelSalud += edificio.Beneficio;
                    _miPais.Poblacion.IndiceFelicidad += 2; // Efecto secundario
                    rtbNews.AppendText($"[CONST] {edificio.Nombre} completado. Nivel de salud +{edificio.Beneficio}\n");
                    break;

                case "Cuartel":
                    _miPais.Milicia.CapacidadMaxima += (int)edificio.Beneficio;
                    rtbNews.AppendText($"[CONST] {edificio.Nombre} completado. Capacidad militar +{edificio.Beneficio}\n");
                    break;

                case "Mina":
                    // Las minas generan recursos periódicamente - podrías programar un evento cíclico aquí
                    _miPais.Economia.Recursos["Oro"] += (int)edificio.Beneficio;
                    rtbNews.AppendText($"[CONST] {edificio.Nombre} completada. Producción de oro activada\n");
                    break;
            }

            ActualizarInterfaz();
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
                Nombre = "Investigar Tecnología Militar ($5000, 30 ticks)",
                Tipo = "MIL",
                Costo = 5000,
                Descripcion = "Mejora Poder de Fuego en +0.3",
                Accion = () => IniciarInvestigacionMilitar()
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Abrir Mapa de Operaciones",
                Tipo = "MIL",
                Costo = 0,
                Descripcion = "Ver territorios y planificar invasiones",
                Accion = () => {
                    using (var fm = new FormMapa(_partida))
                    {
                        fm.ShowDialog(this);
                    }
                    RefrescarEstadoMapa();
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

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Construir Fábrica ($5000, 15 ticks)",
                Tipo = "CONST",
                Costo = 5000,
                Descripcion = "Aumenta capacidad de producción en +20",
                Accion = () => IniciarConstruccion("Fabrica", 5000, 15, 20f)
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Construir Hospital ($4000, 12 ticks)",
                Tipo = "CONST",
                Costo = 4000,
                Descripcion = "Aumenta nivel de salud en +5",
                Accion = () => IniciarConstruccion("Hospital", 4000, 12, 5f)
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Construir Cuartel ($3000, 10 ticks)",
                Tipo = "CONST",
                Costo = 3000,
                Descripcion = "Aumenta capacidad máxima de tropas en +500",
                Accion = () => IniciarConstruccion("Cuartel", 3000, 10, 500f)
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Construir Pozo de Petróleo ($8000, 20 ticks)",
                Tipo = "CONST",
                Costo = 8000,
                Descripcion = "Genera 10 unidades de petróleo por tick automáticamente",
                Accion = () => IniciarConstruccionRecurso("PozoPetroleo", 8000, 20, "Petróleo", 10)
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Construir Mina de Oro ($7000, 18 ticks)",
                Tipo = "CONST",
                Costo = 7000,
                Descripcion = "Genera 5 unidades de oro por tick",
                Accion = () => IniciarConstruccionRecurso("MinaOro", 7000, 18, "Oro", 5)
            });

            // COMERCIO INTERNACIONAL
            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Vender Petróleo (100 unidades)",
                Tipo = "COMERCIO",
                Costo = 0,
                Descripcion = $"Ingresos estimados: ${_miPais.Economia.PreciosMercado["Petróleo"] * 100}",
                Accion = () => ComerciarRecurso("Petróleo", 100, "vender")
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Vender Oro (50 unidades)",
                Tipo = "COMERCIO",
                Costo = 0,
                Descripcion = $"Ingresos estimados: ${_miPais.Economia.PreciosMercado["Oro"] * 50}",
                Accion = () => ComerciarRecurso("Oro", 50, "vender")
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Importar Uranio (20 unidades)",
                Tipo = "COMERCIO",
                Costo = (int)(_miPais.Economia.PreciosMercado["Uranio"] * 20 * 1.2f), // Costo con impuesto
                Descripcion = "Comprar uranio para proyectos nucleares (muy caro)",
                Accion = () => ComerciarRecurso("Uranio", 20, "comprar")
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Declarar Estado de Emergencia",
                Tipo = "CRISIS",
                Costo = 0,
                Descripcion = "Sube estabilidad +10, pero baja felicidad -15. Para evitar golpe.",
                Accion = () => {
                    _miPais.IndiceEstabilidad += 10;
                    _miPais.Poblacion.IndiceFelicidad -= 15;
                    _miPais.Economia.CapacidadProduccion *= 0.9f; // Costo económico
                    rtbNews.AppendText($"🚨 [EMERGENCIA] Estado de excepción declarado. Orden restaurado... por ahora.\n");
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Negociar con Sindicatos ($3000)",
                Tipo = "CRISIS",
                Costo = 3000,
                Descripcion = "Si hay huelga, puede acabarla antes. 50% de éxito.",
                Accion = () => {
                    if (!_crisisActivas.ContainsKey("HUELGA_GENERAL"))
                    {
                        MessageBox.Show("No hay huelga activa para negociar.");
                        return;
                    }

                    if (_miPais.Economia.TesoroNacional >= 3000)
                    {
                        _miPais.Economia.TesoroNacional -= 3000;

                        Random rnd = new Random();
                        if (rnd.Next(0, 100) < 50) // 50% éxito
                        {
                            // Cancelar huelga anticipadamente
                            _motor.CancelarCrisis("HUELGA_GENERAL");
                            _crisisActivas.Remove("HUELGA_GENERAL");
                            _miPais.Economia.CapacidadProduccion *= 0.9f; // Recupera 90% de producción
                            rtbNews.AppendText($"✊ [NEGOCIACIÓN] ¡Acuerdo alcanzado! Huelga terminada anticipadamente.\n");
                        }
                        else
                        {
                            rtbNews.AppendText($"✊ [NEGOCIACIÓN] Sindicatos rechazan oferta. Huelga continúa.\n");
                        }
                    }
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Comprar Vacunas de Emergencia ($8000)",
                Tipo = "CRISIS",
                Costo = 8000,
                Descripcion = "Si hay pandemia, reduce duración a la mitad y salva vidas.",
                Accion = () => {
                    if (!_crisisActivas.ContainsKey("PANDEMIA"))
                    {
                        MessageBox.Show("No hay pandemia activa.");
                        return;
                    }

                    if (_miPais.Economia.TesoroNacional >= 8000)
                    {
                        _miPais.Economia.TesoroNacional -= 8000;
                        _miPais.Poblacion.NivelSalud += 15;

                        // Programar fin anticipado de pandemia
                        _motor.CancelarCrisis("PANDEMIA");
                        _crisisActivas.Remove("PANDEMIA");

                        rtbNews.AppendText($"🦠 [VACUNAS] Vacunación masiva. Pandemia controlada anticipadamente.\n");
                        rtbNews.AppendText($"   Miles de vidas salvadas. Tu popularidad aumenta.\n");
                        _miPais.Poblacion.IndiceFelicidad += 10;
                    }
                }
            });

            listDecisiones.Items.Add(new DecisionItem
            {
                Nombre = "Purga Anti-Corrupción ($2000)",
                Tipo = "CRISIS",
                Costo = 2000,
                Descripcion = "Reduce nivel de corrupción. Riesgo: inestabilidad temporal.",
                Accion = () => {
                    if (_miPais.Economia.TesoroNacional >= 2000)
                    {
                        _miPais.Economia.TesoroNacional -= 2000;
                        _miPais.NivelCorrupcion = Math.Max(0, _miPais.NivelCorrupcion - 20);
                        _miPais.IndiceEstabilidad -= 5; // Costo político
                        rtbNews.AppendText($"⚖️ [PURGA] Funcionarios corruptos encarcelados. Corrupción -20.\n");
                    }
                }
            });


        }


        private void IniciarInvestigacionMilitar()
        {
            if (_miPais.Economia.TesoroNacional < 5000)
            {
                MessageBox.Show("Fondos insuficientes");
                return;
            }

            _miPais.Economia.TesoroNacional -= 5000;

            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 30,
                prioridad: 3,
                tipo: "MIL",
                nombre: "Investigación Militar Completada",
                accion: () => {
                    _miPais.Milicia.PoderFuego += 0.3f;
                    rtbNews.AppendText("[MIL] Investigación completada. Poder de fuego +0.3\n");
                },
                ciclico: false,
                intervalo: 0
            ));

            rtbNews.AppendText("[MIL] Investigación militar iniciada (30 ticks)...\n");
        }

        private void DispararCrisisAleatoria()
        {
            // Solo evaluar crisis cada 10 ticks
            if (_motor.RelojSimulacion % 10 != 0) return;

            Random rnd = new Random();
            int r = rnd.Next(0, 100);

            // Probabilidades condicionales (PDF página 17 extendido)
            float probPandemia = 5 + (100 - _miPais.Poblacion.NivelSalud) * 0.2f;
            float probTerremoto = 3;
            float probCrisisEconomica = _miPais.Economia.TesoroNacional < 0 ? 15 : 2;
            float probHuelga = _miPais.Poblacion.IndiceFelicidad < 40 ? 10 : 3;
            float probCorrupcion = _miPais.NivelCorrupcion > 30 ? 12 : 4;
            float probSequia = _miPais.Economia.Recursos.ContainsKey("Agricultura") &&
                               _miPais.Economia.Recursos["Agricultura"] > 100 ? 5 : 2;

            // Evaluar golpe de estado primero (especial - no es aleatorio puro)
            EvaluarGolpeDeEstado();

            // Crisis aleatorias (solo si no hay crisis del mismo tipo activa)
            float acumulado = 0;

            // Pandemia
            if (r < probPandemia && _miPais.Poblacion.NivelSalud < 40 && !_crisisActivas.ContainsKey("PANDEMIA"))
            {
                IniciarCrisisPandemia();
                return; // Solo una crisis por evaluación
            }
            acumulado += probPandemia;

            // Terremoto
            if (r >= acumulado && r < acumulado + probTerremoto && !_crisisActivas.ContainsKey("TERREMOTO"))
            {
                IniciarCrisisTerremoto();
                return;
            }
            acumulado += probTerremoto;

            // Crisis Económica
            if (r >= acumulado && r < acumulado + probCrisisEconomica && !_crisisActivas.ContainsKey("CRISIS_ECONOMICA"))
            {
                IniciarCrisisEconomica();
                return;
            }
            acumulado += probCrisisEconomica;

            // Huelga General
            if (r >= acumulado && r < acumulado + probHuelga && !_crisisActivas.ContainsKey("HUELGA_GENERAL"))
            {
                IniciarHuelgaGeneral();
                return;
            }
            acumulado += probHuelga;

            // Corrupción
            if (r >= acumulado && r < acumulado + probCorrupcion && !_crisisActivas.ContainsKey("CORRUPCION"))
            {
                IniciarCrisisCorrupcion();
                return;
            }
            acumulado += probCorrupcion;

            // Sequía
            if (r >= acumulado && r < acumulado + probSequia && !_crisisActivas.ContainsKey("SEQUÍA"))
            {
                IniciarCrisisSequia();
                return;
            }
        }

        private void IniciarCrisisPandemia()
        {
            string idCrisis = "PANDEMIA";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"🦠 [CRISIS] Pandemia declarada. Duración: 60 ticks. ¡Cuarentena inmediata!\n");

            // Efecto inmediato
            _miPais.Poblacion.NivelSalud -= 20;
            _miPais.Economia.TesoroNacional -= 5000; // Gasto emergencia
            _miPais.Poblacion.IndiceFelicidad -= 15;

            // Crear lista de IDs para esta crisis
            var idsCrisis = new List<Guid>();

            // EVENTO CÍCLICO 1: Mortalidad cada 5 ticks (12 veces en total)
            var eventoMortalidad = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 5,
                prioridad: 1,
                tipo: "CRISIS",
                nombre: "Mortalidad Pandemia",
                accion: () => {
                    int muertes = (int)(_miPais.Poblacion.TotalHabitantes * 0.005); // 0.5% población
                    _miPais.Poblacion.TotalHabitantes -= muertes;
                    _miPais.Economia.CapacidadProduccion *= 0.95f; // Producción cae
                    rtbNews.AppendText($"🦠 [PANDEMIA] {muertes:N0} fallecimientos. Producción -5%\n");
                },
                ciclico: true,
                intervalo: 5, // Cada 5 ticks
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoMortalidad.Id);
            _motor.PlanificarEvento(eventoMortalidad);

            // EVENTO CÍCLICO 2: Gasto sanitario cada 10 ticks
            var eventoGasto = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 10,
                prioridad: 2,
                tipo: "CRISIS",
                nombre: "Gasto Sanitario Pandemia",
                accion: () => {
                    _miPais.Economia.TesoroNacional -= 1000;
                    rtbNews.AppendText($"🦠 [PANDEMIA] Gasto sanitario: -$1,000\n");
                },
                ciclico: true,
                intervalo: 10,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoGasto.Id);
            _motor.PlanificarEvento(eventoGasto);

            // REGISTRAR en motor
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // EVENTO DE FIN (no cíclico): Cancela todo a los 60 ticks
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 60,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Fin de Pandemia",
                accion: () => FinalizarCrisis(idCrisis, "Pandemia controlada. La vacuna ha llegado."),
                ciclico: false,
                intervalo: 0
            ));
        }

        private void IniciarCrisisTerremoto()
        {
            string idCrisis = "TERREMOTO";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"🌋 [CRISIS] Terremoto devastador. Infraestructura dañada. Duración: 20 ticks\n");

            // Daño inmediato
            int edificiosDestruidos = _miPais.Economia.Edificios.Count / 5; // 20% de edificios
            for (int i = 0; i < edificiosDestruidos && _miPais.Economia.Edificios.Count > 0; i++)
            {
                var edificio = _miPais.Economia.Edificios.FirstOrDefault(e => e.Estado == "Activo");
                if (edificio != null)
                {
                    edificio.Estado = "Destruido";
                    _miPais.Economia.CapacidadProduccion -= edificio.Beneficio;
                }
            }

            _miPais.Economia.TesoroNacional -= 8000; // Reconstrucción
            _miPais.IndiceEstabilidad -= 10;

            var idsCrisis = new List<Guid>();

            // Reconstrucción gradual (cada 5 ticks mejora algo)
            var eventoReconstruccion = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 5,
                prioridad: 3,
                tipo: "CRISIS",
                nombre: "Reconstrucción Terremoto",
                accion: () => {
                    var destruido = _miPais.Economia.Edificios.FirstOrDefault(e => e.Estado == "Destruido");
                    if (destruido != null)
                    {
                        destruido.Estado = "Activo";
                        _miPais.Economia.CapacidadProduccion += destruido.Beneficio / 2;
                        rtbNews.AppendText($"🌋 [TERREMOTO] {destruido.Nombre} parcialmente reconstruido\n");
                    }
                },
                ciclico: true,
                intervalo: 5,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoReconstruccion.Id);
            _motor.PlanificarEvento(eventoReconstruccion);
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // Fin a los 20 ticks
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 20,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Fin de Emergencia Terremoto",
                accion: () => FinalizarCrisis(idCrisis, "Reconstrucción completada. Zona estabilizada."),
                ciclico: false,
                intervalo: 0
            ));
        }

        // ==================== CRISIS: CRISIS ECONÓMICA (40 ticks) ====================
        private void IniciarCrisisEconomica()
        {
            string idCrisis = "CRISIS_ECONOMICA";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"📉 [CRISIS] Colapso de mercados. Recesión económica. Duración: 40 ticks\n");

            // Efecto inmediato
            _miPais.Economia.Inflacion += 20;
            _miPais.Economia.TasaImpuestos *= 0.8f; // Recaudación cae
            _miPais.Poblacion.IndiceFelicidad -= 20;

            var idsCrisis = new List<Guid>();

            // Degradación económica cíclica
            var eventoDegradacion = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 5,
                prioridad: 2,
                tipo: "CRISIS",
                nombre: "Degradación Económica",
                accion: () => {
                    _miPais.Economia.Pib *= 0.9f; // PIB cae 10% cada 5 ticks
                    _miPais.Economia.CapacidadProduccion *= 0.95f;
                    rtbNews.AppendText($"📉 [CRISIS ECON] PIB en caída: ${_miPais.Economia.Pib:N0}\n");
                },
                ciclico: true,
                intervalo: 5,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoDegradacion.Id);
            _motor.PlanificarEvento(eventoDegradacion);
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // Fin a los 40 ticks
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 40,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Recuperación Económica",
                accion: () => {
                    FinalizarCrisis(idCrisis, "Mercados estabilizados. Recuperación en curso.");
                    _miPais.Economia.Pib *= 1.2f; // Bonus de recuperación
                },
                ciclico: false,
                intervalo: 0
            ));
        }
        private void EvaluarGolpeDeEstado()
        {
            // El golpe de estado no es una crisis con duración, es condición de derrota instantánea
            // PERO podemos tener "INTENTO DE GOLPE" que se puede contrarrestar

            if (_miPais.IndiceEstabilidad <= 15 && !_crisisActivas.ContainsKey("INTENTO_GOLPE"))
            {
                IniciarIntentoDeGolpe();
            }
        }

        private void IniciarIntentoDeGolpe()
        {
            string idCrisis = "INTENTO_GOLPE";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"⚔️ [CRISIS POLÍTICA] ¡Intento de Golpe de Estado en curso!\n");
            rtbNews.AppendText($"   El ejército está inquieto. Estabilidad crítica: {_miPais.IndiceEstabilidad:F1}%\n");
            rtbNews.AppendText($"   Tienes 15 ticks para subir estabilidad por encima de 20% o caerás.\n");

            // Efecto inmediato: paralización parcial
            _miPais.Economia.CapacidadProduccion *= 0.7f; // Producción cae por inestabilidad
            _miPais.Poblacion.IndiceFelicidad -= 10;

            var idsCrisis = new List<Guid>();

            // Evento cíclico: degradación de estabilidad cada 3 ticks
            var eventoDegradacion = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 3,
                prioridad: 1,
                tipo: "CRISIS",
                nombre: "Escalada Golpe de Estado",
                accion: () => {
                    _miPais.IndiceEstabilidad -= 2; // Caída acelerada

                    if (_miPais.IndiceEstabilidad <= 0)
                    {
                        // GOLPE EXITOSO - Fin de juego manejado por VerificarCondicionesFinJuego
                        rtbNews.AppendText($"💥 [GOLPE] ¡El ejército ha tomado el palacio de gobierno!\n");
                    }
                    else if (_miPais.IndiceEstabilidad <= 5)
                    {
                        rtbNews.AppendText($"⚔️ [GOLPE] Los tanques están en las calles. ¡Actúa ahora!\n");
                    }
                    else
                    {
                        rtbNews.AppendText($"⚔️ [GOLPE] Tensión aumentando... Estabilidad: {_miPais.IndiceEstabilidad:F1}%\n");
                    }
                },
                ciclico: true,
                intervalo: 3,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoDegradacion.Id);
            _motor.PlanificarEvento(eventoDegradacion);
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // Si no recupera estabilidad en 15 ticks, el golpe es inevitable
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 15,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Resolución Golpe de Estado",
                accion: () => {
                    if (_miPais.IndiceEstabilidad > 20)
                    {
                        // Superó la crisis
                        FinalizarCrisis(idCrisis, "¡Golpe frustrado! Has mantenido el control del gobierno.");
                        _miPais.IndiceEstabilidad += 10; // Bonus por superar crisis
                    }
                    else
                    {
                        // Golpe consumado - VerificarCondicionesFinJuego detectará Estabilidad <= 0
                        _miPais.IndiceEstabilidad = 0; // Forzar derrota
                        _motor.CancelarCrisis(idCrisis);
                        _crisisActivas.Remove(idCrisis);
                    }
                },
                ciclico: false,
                intervalo: 0
            ));
        }

        // ==================== CRISIS: HUELGA GENERAL (25 ticks) ====================
        private void IniciarHuelgaGeneral()
        {
            string idCrisis = "HUELGA_GENERAL";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"✊ [CRISIS SOCIAL] Huelga general indefinida. Producción paralizada. 25 ticks.\n");

            // Efecto inmediato
            _miPais.Economia.CapacidadProduccion = 0; // Producción a cero
            _miPais.Poblacion.IndiceFelicidad += 5; // Corto plazo: felicidad sube (menos trabajo)

            var idsCrisis = new List<Guid>();

            // Pérdida económica cíclica
            var eventoPerdida = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 5,
                prioridad: 2,
                tipo: "CRISIS",
                nombre: "Pérdida Económica Huelga",
                accion: () => {
                    _miPais.Economia.TesoroNacional -= 2000; // Pérdida por día sin producción
                    _miPais.IndiceEstabilidad -= 3; // Presión política aumenta
                    rtbNews.AppendText($"✊ [HUELGA] Día sin producción. Tesoro -$2,000\n");
                },
                ciclico: true,
                intervalo: 5,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoPerdida.Id);
            _motor.PlanificarEvento(eventoPerdida);
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // Fin: negociación o represión
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 25,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Fin de Huelga",
                accion: () => {
                    FinalizarCrisis(idCrisis, "Huelga resuelta. Producción reanudada al 80%.");
                    _miPais.Economia.CapacidadProduccion *= 0.8f; // No recupera 100% inmediatamente
                    _miPais.Poblacion.IndiceFelicidad -= 10; // Post-huelga: desilusión
                },
                ciclico: false,
                intervalo: 0
            ));
        }

        // ==================== CRISIS: CORRUPCIÓN MASIVA (30 ticks) ====================
        private void IniciarCrisisCorrupcion()
        {
            string idCrisis = "CORRUPCION";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"💰 [CRISIS POLÍTICA] Escándalo de corrupción masiva. 30 ticks.\n");
            rtbNews.AppendText($"   Fondos desviados. Transparencia internacional cuestiona tu gobierno.\n");

            // Efecto inmediato
            _miPais.NivelCorrupcion += 30;
            _miPais.Economia.TesoroNacional *= 0.8f; // 20% "desaparece"
            _miPais.IndiceEstabilidad -= 15;

            var idsCrisis = new List<Guid>();

            // Fuga de capitales cíclica
            var eventoFuga = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 5,
                prioridad: 3,
                tipo: "CRISIS",
                nombre: "Fuga de Capitales",
                accion: () => {
                    float fuga = _miPais.Economia.TesoroNacional * 0.05f; // 5% se va cada 5 ticks
                    _miPais.Economia.TesoroNacional -= fuga;
                    rtbNews.AppendText($"💰 [CORRUPCIÓN] Fuga de capitales: -${fuga:N0}\n");
                },
                ciclico: true,
                intervalo: 5,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoFuga.Id);
            _motor.PlanificarEvento(eventoFuga);
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // Fin: investigación concluye
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 30,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Fin Investigación Corrupción",
                accion: () => {
                    FinalizarCrisis(idCrisis, "Investigación cerrada. Algunos funcionarios encarcelados.");
                    _miPais.NivelCorrupcion -= 15; // Mejora pero no vuelve a cero
                },
                ciclico: false,
                intervalo: 0
            ));
        }

        // ==================== CRISIS: SEQUÍA (35 ticks) ====================
        private void IniciarCrisisSequia()
        {
            string idCrisis = "SEQUÍA";
            _crisisActivas[idCrisis] = true;

            rtbNews.AppendText($"🌵 [CRISIS NATURAL] Sequía severa. Agricultura devastada. 35 ticks.\n");

            // Efecto inmediato
            if (_miPais.Economia.Recursos.ContainsKey("Agricultura"))
            {
                _miPais.Economia.Recursos["Agricultura"] *= (int)0.3f; // Pierde 70% de agricultura
            }
            _miPais.Poblacion.NivelSalud -= 10; // Escasez de alimentos
            _miPais.Economia.PreciosMercado["Agricultura"] *= 2; // Precio del alimento sube

            var idsCrisis = new List<Guid>();

            // Hambruna progresiva
            var eventoHambruna = new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 7,
                prioridad: 1,
                tipo: "CRISIS",
                nombre: "Efectos Hambruna",
                accion: () => {
                    _miPais.Poblacion.TotalHabitantes = (int)(_miPais.Poblacion.TotalHabitantes * 0.98); // 2% muere por hambre
                    _miPais.Poblacion.IndiceFelicidad -= 5;
                    rtbNews.AppendText($"🌵 [SEQUÍA] Efectos de hambruna. Población afectada.\n");
                },
                ciclico: true,
                intervalo: 7,
                grupoCrisis: idCrisis
            );

            idsCrisis.Add(eventoHambruna.Id);
            _motor.PlanificarEvento(eventoHambruna);
            _motor.CrisisActivas[idCrisis] = idsCrisis;

            // Fin: llegan lluvias
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + 35,
                prioridad: 1,
                tipo: "CRISIS_END",
                nombre: "Fin de Sequía",
                accion: () => {
                    FinalizarCrisis(idCrisis, "Lluvias torrenciales. La sequía ha terminado.");
                    _miPais.Economia.Recursos["Agricultura"] *= (int)1.5f; // Recuperación parcial
                    _miPais.Economia.PreciosMercado["Agricultura"] /= 1.5f; // Precios bajan
                },
                ciclico: false,
                intervalo: 0
            ));
        }
        // ==================== FINALIZAR CUALQUIER CRISIS ====================
        private void FinalizarCrisis(string idCrisis, string mensajeFinal)
        {
            if (_crisisActivas.ContainsKey(idCrisis))
            {
                // Cancelar todos los eventos cíclicos de esta crisis
                _motor.CancelarCrisis(idCrisis);

                // Remover de lista local
                _crisisActivas.Remove(idCrisis);

                // Mensaje de fin
                rtbNews.AppendText($"✅ [CRISIS END] {mensajeFinal}\n");

                // Efectos de recuperación
                switch (idCrisis)
                {
                    case "PANDEMIA":
                        _miPais.Poblacion.NivelSalud += 10; // Recuperación gradual
                        break;
                    case "TERREMOTO":
                        _miPais.IndiceEstabilidad += 5;
                        break;
                    case "CRISIS_ECONOMICA":
                        _miPais.Poblacion.IndiceFelicidad += 10;
                        break;
                }
            }
        }

        public void AplicarEfectosBatalla(ResultadoBatalla resultado, bool fueInvasion)
        {
            if (resultado.Victoria)
            {
                if (fueInvasion)
                {
                    
                    _miPais.IndiceEstabilidad -= 5;

                }
            }
            else
            {
                
                _miPais.IndiceEstabilidad -= 10;
                _miPais.Poblacion.IndiceFelicidad -= 5; 
            }

           
            int bajasTotales = resultado.TropasAtacantePerdidas + resultado.TropasDefensorPerdidas;
            _miPais.Poblacion.TotalHabitantes -= bajasTotales;

            ActualizarInterfaz();
        }


        private void IniciarConstruccionRecurso(string tipoEdificio, float costo, int duracion, string recursoGenerado, float cantidadPorTick)
        {
            if (_miPais.Economia.TesoroNacional < costo)
            {
                MessageBox.Show("Fondos insuficientes");
                return;
            }

            _miPais.Economia.TesoroNacional -= costo;

            var edificio = new Edificio
            {
                Nombre = $"{tipoEdificio} #{_miPais.Economia.Edificios.Count + 1}",
                Tipo = tipoEdificio,
                CostoConstruccion = costo,
                TiempoConstruccionTotal = duracion,
                TiempoInicio = _motor.RelojSimulacion,
                Estado = "En construcción",
                Beneficio = cantidadPorTick 
            };

            _miPais.Economia.Edificios.Add(edificio);

           
            _motor.PlanificarEvento(new EventoSimulacion(
                tiempo: _motor.RelojSimulacion + duracion,
                prioridad: 2,
                tipo: "CONST",
                nombre: $"Finalizar {edificio.Nombre}",
                accion: () => {
                    edificio.Estado = "Activo";
                    rtbNews.AppendText($"[RECURSO] {edificio.Nombre} activo. Generará {cantidadPorTick} de {recursoGenerado} por tick.\n");

                   
                    _motor.PlanificarEvento(new EventoSimulacion(
                        tiempo: _motor.RelojSimulacion + duracion + 1,
                        prioridad: 5,
                        tipo: "ECON",
                        nombre: $"Producción {recursoGenerado}",
                        accion: () => ProducirRecurso(recursoGenerado, cantidadPorTick),
                        ciclico: true,
                        intervalo: 1 
                    ));
                },
                ciclico: false,
                intervalo: 0
            ));

            rtbNews.AppendText($"[CONST] Construyendo {tipoEdificio}... Generará {recursoGenerado} cuando termine.\n");
        }


        private void ProducirRecurso(string tipo, float cantidad)
        {
            if (_miPais.Economia.Recursos.ContainsKey(tipo))
            {
                _miPais.Economia.Recursos[tipo] += (int)cantidad;
                
                if (_motor.RelojSimulacion % 10 == 0) 
                {
                    rtbNews.AppendText($"[PRODUCCIÓN] +{cantidad} {tipo} (Stock: {_miPais.Economia.Recursos[tipo]})\n");
                }
            }
        }

       
        private void ComerciarRecurso(string tipo, float cantidad, string operacion)
        {
            if (operacion == "vender")
            {
                float ingreso = _miPais.Economia.VenderRecurso(tipo, cantidad);
                if (ingreso > 0)
                {
                    rtbNews.AppendText($"[COMERCIO] Vendidas {cantidad} unidades de {tipo}. Ingresos: ${ingreso}\n");

                   
                    if (tipo == "Petróleo" && cantidad >= 100)
                    {
                        rtbNews.AppendText("[DIPLO] Venta mayorista de petróleo registrada por la ONU\n");
                    }
                }
                else
                {
                    MessageBox.Show($"No tienes suficiente {tipo} para vender");
                }
            }
            else if (operacion == "comprar")
            {
                if (_miPais.Economia.ComprarRecurso(tipo, cantidad))
                {
                    rtbNews.AppendText($"[COMERCIO] Compradas {cantidad} unidades de {tipo}. Impuestos pagados.\n");
                }
                else
                {
                    MessageBox.Show("Fondos insuficientes para importar");
                }
            }
            ActualizarInterfaz();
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

        private void VerificarCondicionesFinJuego()
        {
            if (!_motor.JuegoActivo) return; 

            bool juegoTerminado = false;
            string titulo = "";
            string mensaje = "";
            MessageBoxIcon icono = MessageBoxIcon.Stop;

            // ===================================================================
            // CONDICIONES DE DERROTA (PDF página 20)
            // ===================================================================

            // 1. GOLPE DE ESTADO - Estabilidad <= 0
            if (_miPais.IndiceEstabilidad <= 0)
            {
                juegoTerminado = true;
                titulo = "🇨🇴 GOLPE DE ESTADO 🇨🇴";
                mensaje = $"El ejército ha tomado el poder.\n\n" +
                          $"Estabilidad final: {_miPais.IndiceEstabilidad:F1}%\n" +
                          $"Turnos sobrevividos: {_motor.RelojSimulacion}\n\n" +
                          $"Has sido derrocado y exiliado.";
                icono = MessageBoxIcon.Stop;

                // Efecto visual opcional: cambiar color de la interfaz a rojo antes de cerrar
                this.BackColor = System.Drawing.Color.DarkRed;
            }

            // 2. BANCARROTA NACIONAL - Tesoro < -100,000 (PDF dice -1,000,000 pero eso es casi imposible, ajusta a -100k)
            else if (_miPais.Economia.TesoroNacional < -100000)
            {
                juegoTerminado = true;
                titulo = "💸 BANCARROTA NACIONAL 💸";
                mensaje = $"El país ha colapsado económicamente.\n\n" +
                          $"Deuda acumulada: ${Math.Abs(_miPais.Economia.TesoroNacional):N0}\n" +
                          $"El FMI ha intervenido el gobierno.\n\n" +
                          $"Game Over.";
                icono = MessageBoxIcon.Stop;
            }

            // 3. REVOLUCIÓN POPULAR - Felicidad < 20 durante 10 ticks consecutivos (DERROTA)
            else if (_miPais.Poblacion.IndiceFelicidad < 20)
            {
                _ticksFelicidadBaja++;
                if (_ticksFelicidadBaja >= TicksLimiteFelicidad)
                {
                    juegoTerminado = true;
                    titulo = "🔥 REVOLUCIÓN POPULAR 🔥";
                    mensaje = $"La población ha tomado los medios de producción.\n\n" +
                              $"Felicidad promedio: {_miPais.Poblacion.IndiceFelicidad:F1}%\n" +
                              $"El pueblo te ha expulsado del poder.\n\n" +
                              $"Fin de la simulación.";
                    icono = MessageBoxIcon.Stop;
                }
            }
            else
            {
                _ticksFelicidadBaja = 0; 
            }

            // ===================================================================
            // CONDICIONES DE VICTORIA
            // ===================================================================

            // 4. VICTORIA MILITAR - Conquistar 80% de Latinoamérica
            if (!juegoTerminado)
            {
                int territoriosJugador = _partida.Mapa.ContarTerritoriosPorDueno(Partida.DuenoJugador);
                int totalTerritorios = _partida.Mapa.Territorios.Count;
                double porcentajeControl = (double)territoriosJugador / totalTerritorios;

                if (porcentajeControl >= 0.8) // 80% de control
                {
                    juegoTerminado = true;
                    titulo = "🎉 VICTORIA MILITAR 🎉";
                    mensaje = $"¡Has unificado Latinoamérica bajo tu mando!\n\n" +
                              $"Territorios controlados: {territoriosJugador}/{totalTerritorios} ({porcentajeControl:P0})\n" +
                              $"Tesoro final: ${_miPais.Economia.TesoroNacional:N0}\n" +
                              $"Población bajo tu mando: {_miPais.Poblacion.TotalHabitantes:N0}\n\n" +
                              $"Eres el líder supremo de la patria grande.";
                    icono = MessageBoxIcon.Exclamation;
                }
            }

            // 5. VICTORIA ECONÓMICA - PIB > 100,000 durante 12 ticks consecutivos
            if (!juegoTerminado && _miPais.Economia.Pib > 100000)
            {
                _ticksProsperidad++;
                if (_ticksProsperidad >= TicksVictoriaEconomica)
                {
                    juegoTerminado = true;
                    titulo = "🏆 VICTORIA ECONÓMICA 🏆";
                    mensaje = $"¡Prosperidad sostenida alcanzada!\n\n" +
                              $"PIB: ${_miPais.Economia.Pib:N0}\n" +
                              $"Tesoro: ${_miPais.Economia.TesoroNacional:N0}\n" +
                              $"Has convertido al país en una potencia económica mundial.\n\n" +
                              $"Excelente gestión fiscal.";
                    icono = MessageBoxIcon.Asterisk;
                }
            }
            else
            {
                _ticksProsperidad = 0; // Reset si baja el PIB
            }

            // 6. VICTORIA DIPLOMÁTICA (Opcional) - Reputación ONU > 90 y tratados con todos
            // Esto requeriría implementar el DiplomacyManager completo primero

            // ===================================================================
            // EJECUTAR FIN DE JUEGO
            // ===================================================================

            if (juegoTerminado)
            {
                _motor.JuegoActivo = false;
                gameTimer.Stop();

                // Mostrar estadísticas finales
                mensaje += $"\n\n ESTADÍSTICAS FINALES:\n" +
                           $"Turnos totales: {_motor.RelojSimulacion}\n" +
                           $"Felicidad final: {_miPais.Poblacion.IndiceFelicidad:F1}%\n" +
                           $"Estabilidad final: {_miPais.IndiceEstabilidad:F1}%\n" +
                           $"Edificios construidos: {_miPais.Economia.Edificios.Count}";

                MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, icono);

                // Opción A: Cerrar solo el FormGame y volver al menú principal
                this.DialogResult = DialogResult.OK; // o DialogResult.Cancel según prefieras
                this.Close();

                // Opción B: Si quieres que se cierre toda la aplicación
                // Application.Exit();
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

   
