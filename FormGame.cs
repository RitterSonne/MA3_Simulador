using System;
using System.Windows.Forms;
using MA3_Simulador.Models;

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

        public FormGame(Partida partida)
        {
            InitializeComponent();
            _partida = partida ?? throw new ArgumentNullException(nameof(partida));
            _playerName = _partida.NombreJugador;
            _difficulty = _partida.Dificultad;
            _totalTurns = _partida.TurnosMaximos;
            _currentTurn = _partida.TurnoActual;
            this.Load += FormGame_Load;
            // prepare interactive map state
            _hoveredTerritorioId = null;
            _selectedTerritorioId = null;
            _dragging = false;
            // ToolTip is not created by the designer in this project; create it here.
            toolTip1 = new ToolTip();
        }

        // Interactive map state
        private string _hoveredTerritorioId;
        private string _selectedTerritorioId;
        private bool _dragging;
        private ToolTip toolTip1;

        private void RefrescarEstadoMapa()
        {
            try
            {
                if (this.tblMapa == null || this.lstResumenMapa == null || _partida == null) return;
                // Actualizar resumen de territorios
                this.lstResumenMapa.Items.Clear();
                foreach (var line in _partida.Mapa.LineasResumenOrdenadas())
                {
                    this.lstResumenMapa.Items.Add(line);
                }

                // Actualizar algunos indicadores en el dashboard usando datos reales
                int territoriosJugador = _partida.Mapa.ContarTerritoriosPorDueno(Partida.DuenoJugador);
                int tropasJugador = _partida.Mapa.TropasTotalesPorDueno(Partida.DuenoJugador);
                // Mostrar en labels específicos
                if (this.lblPlayerTerritories != null)
                    this.lblPlayerTerritories.Text = $"Territorios: {territoriosJugador}";
                if (this.lblPlayerTroops != null)
                    this.lblPlayerTroops.Text = $"Tropas: {tropasJugador}";

                // Force map redraw for overlays
                if (this.picMapaMain != null)
                    this.picMapaMain.Invalidate();
            }
            catch
            {
                // no romper la UI por errores de refresco
            }
        }

        private void FormGame_Load(object sender, EventArgs e)
        {
            // Adjust splitters safely after the form has layouted and sizes are available.
            // First adjust the outer splitter, then the inner one. Make the map area larger
            // so the central map occupies more space while details remain on the sides.
            SetSafeSplitterDistance(this.splitMain, 0.18);   // smaller left indicators column
            SetSafeSplitterDistance(this.splitRight, 0.62);  // keep right area for policies/news
            // splitCenter is nested in splitRight.Panel1; adjust after the outer splitters.
            // Give the map ~65% of the center area so it is the visual focus.
            SetSafeSplitterDistance(this.splitCenter, 0.70);

            CargarDecisionesDummy();
            ActualizarDashboard();
            // Refresh map area and summary
            RefrescarEstadoMapa();
        }

        private void picMapaMain_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                var g = e.Graphics;
                if (_partida == null || _partida.Mapa == null) return;

                // Simple overlay: draw small colored circles for territories owned by player
                // We don't have exact coordinates per territory; distribute points deterministically
                int w = this.picMapaMain.ClientSize.Width;
                int h = this.picMapaMain.ClientSize.Height;
                if (w <= 0 || h <= 0) return;

                // Determine the rectangle where the image is actually drawn inside PictureBox when SizeMode=Zoom
                System.Drawing.Rectangle imgRect = GetImageDrawRectangle(this.picMapaMain);

                foreach (var t in _partida.Mapa.Territorios.Values)
                {
                    System.Drawing.PointF norm;
                    if (_partida.Mapa.CoordenadasNormalized != null && _partida.Mapa.CoordenadasNormalized.TryGetValue(t.Id, out norm))
                    {
                        int x = imgRect.Left + (int)(norm.X * imgRect.Width);
                        int y = imgRect.Top + (int)(norm.Y * imgRect.Height);

                        // choose color by owner
                        System.Drawing.Color color = t.DuenoId == Partida.DuenoJugador ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Red;
                        using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(200, color)))
                        using (var pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1))
                        {
                            int size = 8 + Math.Min(24, Math.Max(4, t.Tropas));
                            var rect = new System.Drawing.Rectangle(x - size / 2, y - size / 2, size, size);
                            g.FillEllipse(brush, rect);
                            g.DrawEllipse(pen, rect);
                            // highlight selection
                            if (_selectedTerritorioId != null && string.Equals(_selectedTerritorioId, t.Id, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var selPen = new System.Drawing.Pen(System.Drawing.Color.Yellow, 2))
                                {
                                    g.DrawEllipse(selPen, rect);
                                }
                            }
                            // store bounds in tag dictionary for hit testing
                            _lastMarkerBounds[t.Id] = rect;
                        }
                    }
                }
            }
            catch
            {
                // ignore paint errors
            }
        }

        // Track last marker bounds for hit testing
        private readonly System.Collections.Generic.Dictionary<string, System.Drawing.Rectangle> _lastMarkerBounds = new System.Collections.Generic.Dictionary<string, System.Drawing.Rectangle>(StringComparer.OrdinalIgnoreCase);

        private void picMapaMain_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            try
            {
                if (toolTip1 == null) toolTip1 = new ToolTip();
                if (this.picMapaMain == null || _partida == null || _partida.Mapa == null) return;
                // If dragging and a territory is selected, update its normalized coordinates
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

                // hover hit testing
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
                // start drag if clicking on selected marker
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
                // select hovered territory on click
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

        // Computes the rectangle where the PictureBox actually draws the image when SizeMode = Zoom
        private System.Drawing.Rectangle GetImageDrawRectangle(PictureBox pb)
        {
            if (pb == null || pb.Image == null) return new System.Drawing.Rectangle(0, 0, pb.ClientSize.Width, pb.ClientSize.Height);

            var img = pb.Image;
            float imageRatio = (float)img.Width / img.Height;
            float boxRatio = (float)pb.ClientSize.Width / pb.ClientSize.Height;

            if (imageRatio > boxRatio)
            {
                // image is wider relative to box -> full width, letterbox vertical
                int drawWidth = pb.ClientSize.Width;
                int drawHeight = (int)(drawWidth / imageRatio);
                int top = (pb.ClientSize.Height - drawHeight) / 2;
                return new System.Drawing.Rectangle(0, top, drawWidth, drawHeight);
            }
            else
            {
                // image is taller relative to box -> full height, pillarbox horizontal
                int drawHeight = pb.ClientSize.Height;
                int drawWidth = (int)(drawHeight * imageRatio);
                int left = (pb.ClientSize.Width - drawWidth) / 2;
                return new System.Drawing.Rectangle(left, 0, drawWidth, drawHeight);
            }
        }

        // Helper to safely clamp and assign SplitterDistance based on current runtime size.
        private void SetSafeSplitterDistance(SplitContainer sc, double ratio)
        {
            if (sc == null)
                return;

            // Determine relevant dimension depending on orientation
            int dimension = sc.Orientation == Orientation.Vertical ? sc.Width : sc.Height;
            int usable = Math.Max(1, dimension - sc.SplitterWidth);

            int desired = (int)Math.Round(usable * ratio);
            int min = sc.Panel1MinSize;
            int max = usable - sc.Panel2MinSize;

            if (max < min)
            {
                // Can't set a valid splitter distance given the min sizes; skip adjusting
                return;
            }

            int dist = Clamp(desired, min, max);
            try
            {
                sc.SplitterDistance = dist;
            }
            catch
            {
                // If assignment still fails for any race condition, ignore to avoid crashing at startup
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
            // Apply end-of-turn: execute queued orders, give reinforcements, advance turn
            var log = _partida.AplicarFinDeTurno();
            // Show turn summary / log
            if (log != null && log.Count > 0)
            {
                var msg = string.Join("\n", log);
                MessageBox.Show(msg, "Resultados del turno");
            }
            using (var summary = new FormTurnSummary())
            {
                summary.ShowDialog(this);
            }
            // Refresh dashboard from partida
            _currentTurn = _partida.TurnoActual;
            ActualizarDashboard();
            RefrescarEstadoMapa();
        }

        private void btnApplyPolicy_Click(object sender, EventArgs e)
        {
            string policyName = GetSelectedPolicyName();
            if (!string.IsNullOrEmpty(policyName))
            {
                rtbNews.AppendText($"Aplicada decisión: {policyName}\n");
                stsLastAction.Text = $"Aplicada decisión: {policyName}";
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
                    rtbNews.AppendText($"Evento resuelto: opción elegida {choice}\n");
                    stsLastAction.Text = $"Evento: elección {choice}";
                }
            }
        }

        private void gridPolicies_SelectionChanged(object sender, EventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid != null && grid.SelectedRows.Count > 0)
            {
                var row = grid.SelectedRows[0];
                txtPolicyDetails.Text = $"Decisión: {row.Cells["colName"].Value}\r\nCoste: {row.Cells["colCost"].Value}\r\nImpacto: {row.Cells["colImpact"].Value}\r\nDescripción: {row.Cells["colDescription"].Value}";
            }
        }

        private string GetSelectedPolicyName()
        {
            DataGridView grid = null;
            switch (tabPolicies.SelectedTab.Name)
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
            // Configurar columnas explícitas
            void SetupGrid(DataGridView grid)
            {
                grid.Columns.Clear();
                var colName = new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Decisión" };
                var colCost = new DataGridViewTextBoxColumn { Name = "colCost", HeaderText = "Coste" };
                var colImpact = new DataGridViewTextBoxColumn { Name = "colImpact", HeaderText = "Impacto" };
                var colDescription = new DataGridViewTextBoxColumn { Name = "colDescription", HeaderText = "Descripción", Visible = false };
                grid.Columns.AddRange(colName, colCost, colImpact, colDescription);
            }
            SetupGrid(gridEconomyPolicies);
            SetupGrid(gridSocialPolicies);
            SetupGrid(gridSecurityPolicies);
            SetupGrid(gridForeignPolicies);

            // Dummy data
            for (int i = 1; i <= 10; i++)
            {
                gridEconomyPolicies.Rows.Add($"EcoPol {i}", 100 * i, $"Impacto {i}", $"Descripción economía {i}");
                gridSocialPolicies.Rows.Add($"SocPol {i}", 80 * i, $"Impacto {i}", $"Descripción social {i}");
                gridSecurityPolicies.Rows.Add($"SegPol {i}", 90 * i, $"Impacto {i}", $"Descripción seguridad {i}");
                gridForeignPolicies.Rows.Add($"ExtPol {i}", 70 * i, $"Impacto {i}", $"Descripción exterior {i}");
            }

            // Asignar eventos de selección
            gridEconomyPolicies.SelectionChanged += gridPolicies_SelectionChanged;
            gridSocialPolicies.SelectionChanged += gridPolicies_SelectionChanged;
            gridSecurityPolicies.SelectionChanged += gridPolicies_SelectionChanged;
            gridForeignPolicies.SelectionChanged += gridPolicies_SelectionChanged;
        }

        private void ActualizarDashboard()
        {
            lblTurnDate.Text = $"Turno {_currentTurn} / Ene 2026";
            lblApproval.Text = $"Aprobación: {_rnd.Next(30, 70)}%";
            lblBudget.Text = $"Presupuesto: {_rnd.Next(500, 5000)}";
            lblPoliticalCapital.Text = $"Capital político: {_rnd.Next(5, 20)}";

            pbInflation.Value = _rnd.Next(0, 101);
            lblInflationValue.Text = pbInflation.Value.ToString();
            pbUnemployment.Value = _rnd.Next(0, 101);
            lblUnemploymentValue.Text = pbUnemployment.Value.ToString();
            pbGDP.Value = _rnd.Next(0, 101);
            lblGDPValue.Text = pbGDP.Value.ToString();
            pbDebt.Value = _rnd.Next(0, 101);
            lblDebtValue.Text = pbDebt.Value.ToString();
            pbSecurity.Value = _rnd.Next(0, 101);
            lblSecurityValue.Text = pbSecurity.Value.ToString();
            pbStability.Value = _rnd.Next(0, 101);
            lblStabilityValue.Text = pbStability.Value.ToString();

            lstAlerts.Items.Clear();
            lstAlerts.Items.Add("Inflación alta");
            lstAlerts.Items.Add("Huelgas en sector público");
            lstAlerts.Items.Add("Protestas estudiantiles");

            stsGameState.Text = "Estado: Estable";
            stsLastAction.Text = "Listo";
        }
    }
}