using System;
using System.Linq;
using System.Windows.Forms;
using MA3_Simulador.MapaMilitar;

namespace MA3_Simulador
{
    public class FormMapa : Form
    {
        private PictureBox picMapa;
        private ComboBox cboOrigen;
        private ComboBox cboDestino;
        private NumericUpDown nudCantidad;
        private Button btnMover;
        private Button btnCerrar;
        private RichTextBox rtbLog;
        private Label lblOrigenInfo;

        private readonly Models.Partida _partida;
        private MapaLatam mapa => _partida.Mapa;

        private ListBox lstOrdenes;
        // Interactive map state for this dialog
        private string _hoveredTerritorioId;
        private string _selectedTerritorioId;
        private bool _dragging;
        private readonly System.Collections.Generic.Dictionary<string, System.Drawing.Rectangle> _lastMarkerBounds = new System.Collections.Generic.Dictionary<string, System.Drawing.Rectangle>(System.StringComparer.OrdinalIgnoreCase);
        private ToolTip toolTip1;

        public FormMapa(Models.Partida partida)
        {
            _partida = partida ?? throw new ArgumentNullException(nameof(partida));
            InitializeComponent();
            LoadTerritoriosToLists();
            // Use the parameterless refresh that operates on the field-initialized `lstOrdenes`.
            RefreshOrdenesList();
        }

        private void InitializeComponent()
        {
            this.picMapa = new PictureBox();
            this.cboOrigen = new ComboBox();
            this.cboDestino = new ComboBox();
            this.nudCantidad = new NumericUpDown();
            this.btnMover = new Button();
            this.btnCerrar = new Button();
            this.rtbLog = new RichTextBox();
            this.lblOrigenInfo = new Label();
            this.lstOrdenes = new ListBox();

            this.Text = "Mapa Militar - LATAM";
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            // picMapa
            this.picMapa.Location = new System.Drawing.Point(12, 12);
            this.picMapa.Size = new System.Drawing.Size(560, 420);
            this.picMapa.SizeMode = PictureBoxSizeMode.Zoom;
            this.picMapa.Paint += PicMapa_Paint;
            this.picMapa.MouseMove += PicMapa_MouseMove;
            this.picMapa.MouseDown += PicMapa_MouseDown;
            this.picMapa.MouseUp += PicMapa_MouseUp;
            this.picMapa.MouseClick += PicMapa_MouseClick;
            // Prefer the real map image file provided in the project: the JFIF file
            // "Mapa de Latinoamérica (América Latina) - Mapa de América.jfif".
            // Fallbacks: look for 'map_latam.png' or 'Properties\Resources\map_latam.png'.
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory ?? string.Empty;
                var candidates = new[] {
                    System.IO.Path.Combine(baseDir, "Properties", "Mapa de Latinoamérica (América Latina) - Mapa de América.jfif"),
                    System.IO.Path.Combine(baseDir, "map_latam.png"),
                    System.IO.Path.Combine(baseDir, "Properties", "Resources", "map_latam.png")
                };
                bool loaded = false;
                foreach (var p in candidates)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(p) && System.IO.File.Exists(p) && new System.IO.FileInfo(p).Length > 0)
                        {
                            this.picMapa.Image = System.Drawing.Image.FromFile(p);
                            loaded = true;
                            break;
                        }
                    }
                    catch
                    {
                        // ignore this candidate and try next
                    }
                }

                if (!loaded)
                {
                    // As a last resort try resources (if the image was embedded there under any name)
                    try
                    {
                        var rm = Properties.Resources.ResourceManager;
                        var obj = rm?.GetObject("map_latam");
                        if (obj is System.Drawing.Image img)
                        {
                            this.picMapa.Image = img;
                            loaded = true;
                        }
                    }
                    catch
                    {
                        // ignore
                    }
                }
            }
            catch
            {
                // ignore if resource missing or file cannot be loaded
            }

            // If no image was found, create a visible placeholder so the map area is not empty.
            if (this.picMapa.Image == null)
            {
                var bmp = new System.Drawing.Bitmap(this.picMapa.Width > 0 ? this.picMapa.Width : 560,
                                                     this.picMapa.Height > 0 ? this.picMapa.Height : 420);
                using (var g = System.Drawing.Graphics.FromImage(bmp))
                {
                    g.Clear(System.Drawing.Color.FromArgb(240, 240, 240));
                    using (var pen = new System.Drawing.Pen(System.Drawing.Color.DarkGray, 2))
                        g.DrawRectangle(pen, 0, 0, bmp.Width - 1, bmp.Height - 1);
                    using (var font = new System.Drawing.Font("Segoe UI", 20))
                        g.DrawString("MAP LATAM (placeholder)", font, System.Drawing.Brushes.DimGray, new System.Drawing.PointF(20, bmp.Height / 2 - 12));

                    // simple illustrative shapes to resemble land masses
                    g.FillEllipse(System.Drawing.Brushes.SandyBrown, bmp.Width / 6, bmp.Height / 4, 120, 80);
                    g.FillEllipse(System.Drawing.Brushes.SandyBrown, bmp.Width / 2, bmp.Height / 3, 140, 90);
                }
                this.picMapa.Image = bmp;
            }

            // Controls on right panel
            this.cboOrigen.Location = new System.Drawing.Point(590, 30);
            this.cboOrigen.Width = 280;
            this.cboOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboOrigen.SelectedIndexChanged += CboOrigen_SelectedIndexChanged;

            this.lblOrigenInfo.Location = new System.Drawing.Point(590, 60);
            this.lblOrigenInfo.Size = new System.Drawing.Size(280, 60);
            this.lblOrigenInfo.Text = "Origen: -";

            this.cboDestino.Location = new System.Drawing.Point(590, 130);
            this.cboDestino.Width = 280;
            this.cboDestino.DropDownStyle = ComboBoxStyle.DropDownList;

            this.nudCantidad.Location = new System.Drawing.Point(590, 180);
            this.nudCantidad.Width = 120;
            this.nudCantidad.Minimum = 1;
            this.nudCantidad.Maximum = 10000;

            this.btnMover.Location = new System.Drawing.Point(590, 220);
            this.btnMover.Width = 130;
            this.btnMover.Text = "Mover/Atacar";
            this.btnMover.Click += BtnMover_Click;

            this.btnCerrar.Location = new System.Drawing.Point(750, 520);
            this.btnCerrar.Width = 120;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += (s, e) => this.Close();

            this.rtbLog.Location = new System.Drawing.Point(12, 440);
            this.rtbLog.Size = new System.Drawing.Size(860, 70);
            this.rtbLog.ReadOnly = true;

            this.lstOrdenes.Location = new System.Drawing.Point(590, 260);
            this.lstOrdenes.Size = new System.Drawing.Size(280, 120);
            this.lstOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.toolTip1 = new ToolTip();

            this.Controls.Add(this.picMapa);
            this.Controls.Add(this.cboOrigen);
            this.Controls.Add(this.lblOrigenInfo);
            this.Controls.Add(this.cboDestino);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.btnMover);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.lstOrdenes);
        }

        private void PicMapa_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                var g = e.Graphics;
                if (_partida == null || _partida.Mapa == null) return;

                _lastMarkerBounds.Clear();

                var imgRect = GetImageDrawRectangle(this.picMapa);
                if (imgRect.Width <= 0 || imgRect.Height <= 0) return;

                foreach (var t in mapa.Territorios.Values)
                {
                    if (mapa.CoordenadasNormalized != null && mapa.CoordenadasNormalized.TryGetValue(t.Id, out var norm))
                    {
                        int x = imgRect.Left + (int)(norm.X * imgRect.Width);
                        int y = imgRect.Top + (int)(norm.Y * imgRect.Height);
                        var color = t.DuenoId == Models.Partida.DuenoJugador ? System.Drawing.Color.LimeGreen : System.Drawing.Color.Red;
                        using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(200, color)))
                        using (var pen = new System.Drawing.Pen(System.Drawing.Color.Black, 1))
                        {
                            int size = 8 + Math.Min(20, Math.Max(4, t.Tropas));
                            var rect = new System.Drawing.Rectangle(x - size/2, y - size/2, size, size);
                            g.FillEllipse(brush, rect);
                            g.DrawEllipse(pen, rect);
                            if (_selectedTerritorioId != null && string.Equals(_selectedTerritorioId, t.Id, StringComparison.OrdinalIgnoreCase))
                            {
                                using (var selPen = new System.Drawing.Pen(System.Drawing.Color.Yellow, 2))
                                    g.DrawEllipse(selPen, rect);
                            }
                            _lastMarkerBounds[t.Id] = rect;
                        }
                    }
                }
            }
            catch { }
        }

        private void PicMapa_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                if (_dragging && _selectedTerritorioId != null)
                {
                    var imgRect = GetImageDrawRectangle(this.picMapa);
                    if (imgRect.Width > 0 && imgRect.Height > 0)
                    {
                        float nx = (e.X - imgRect.Left) / (float)imgRect.Width;
                        float ny = (e.Y - imgRect.Top) / (float)imgRect.Height;
                        nx = Math.Max(0f, Math.Min(1f, nx));
                        ny = Math.Max(0f, Math.Min(1f, ny));
                        mapa.CoordenadasNormalized[_selectedTerritorioId] = new System.Drawing.PointF(nx, ny);
                        this.picMapa.Invalidate();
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
                    if (hit != null && mapa.Territorios.TryGetValue(hit, out var t))
                    {
                        picMapa.Cursor = Cursors.Hand;
                        var tip = $"{t.Nombre} ({t.Id}) - Tropas: {t.Tropas} - Dueño: {mapa.NombreDueno(t.DuenoId)}";
                        toolTip1.SetToolTip(picMapa, tip);
                    }
                    else
                    {
                        picMapa.Cursor = Cursors.Default;
                        toolTip1.SetToolTip(picMapa, string.Empty);
                    }
                }
            }
            catch { }
        }

        private void PicMapa_MouseDown(object sender, MouseEventArgs e)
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

        private void PicMapa_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void PicMapa_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (_hoveredTerritorioId != null)
                {
                    _selectedTerritorioId = _hoveredTerritorioId;
                    if (mapa.Territorios.TryGetValue(_selectedTerritorioId, out var t))
                    {
                        lblOrigenInfo.Text = $"{t.Nombre}\nDueño: {t.DuenoId}\nTropas: {t.Tropas}";
                    }
                    this.picMapa.Invalidate();
                }
                else
                {
                    _selectedTerritorioId = null;
                    this.picMapa.Invalidate();
                }
            }
            catch { }
        }

        // Computes drawing rectangle for the image inside PictureBox with SizeMode.Zoom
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

        private void LoadTerritoriosToLists()
        {
            var items = mapa.Territorios.Values.OrderBy(t => t.Nombre).ToList();
            cboOrigen.Items.Clear();
            cboDestino.Items.Clear();
            foreach (var t in items)
            {
                cboOrigen.Items.Add(new ComboItem(t.Id, t.Nombre));
                cboDestino.Items.Add(new ComboItem(t.Id, t.Nombre));
            }
            if (cboOrigen.Items.Count > 0) cboOrigen.SelectedIndex = 0;
            if (cboDestino.Items.Count > 0) cboDestino.SelectedIndex = 0;
        }

        private void CboOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ci = cboOrigen.SelectedItem as ComboItem;
            if (ci == null) return;
            if (!mapa.Territorios.TryGetValue(ci.Id, out var t)) return;
            lblOrigenInfo.Text = $"{t.Nombre}\nDueño: {t.DuenoId}\nTropas: {t.Tropas}";
        }

        // En FormMapa.cs - Modifica BtnMover_Click o crea método separado

        private void BtnMover_Click(object sender, EventArgs e)
        {
            var ori = cboOrigen.SelectedItem as ComboItem;
            var dst = cboDestino.SelectedItem as ComboItem;
            if (ori == null || dst == null) return;

            int cantidad = (int)nudCantidad.Value;

            
            var territorioDestino = mapa.Territorios[dst.Id];
            bool esAtaque = territorioDestino.DuenoId != Models.Partida.DuenoJugador;

            if (esAtaque)
            {
               
                var resultado = _partida.ResolverBatalla(ori.Id, dst.Id, cantidad);

           
                rtbLog.AppendText($"[BATALLA] {resultado.Mensaje}\n");

                if (resultado.Victoria && resultado.ConquistaRealizada)
                {
                    rtbLog.AppendText($"[CONQUISTA] ¡{territorioDestino.Nombre} ahora es tuyo!\n");
                   
                }
                else if (!resultado.Victoria)
                {
                    rtbLog.AppendText($"[DERROTA] Retirada forzada. Estabilidad política afectada.\n");
                }
            }
            else
            {
               
                var err = _partida.EncolarOrden(ori.Id, dst.Id, cantidad);
                if (err != null)
                {
                    rtbLog.AppendText($"[ERROR] {err}\n");
                    return;
                }
                rtbLog.AppendText($"[MOVIMIENTO] {ori.Name} → {dst.Name} ({cantidad} tropas)\n");
            }

            RefreshOrdenesList();
            picMapa.Invalidate(); 
        }

        private void RefreshOrdenesList()
        {
            // Defensive checks to avoid NullReferenceException when UI or game state is not fully initialized.
            if (lstOrdenes == null) return;
            if (_partida == null) return;
            if (_partida.OrdenesPendientes == null)
            {
                lstOrdenes.Items.Clear();
                return;
            }

            lstOrdenes.Items.Clear();
            foreach (var o in _partida.OrdenesPendientes)
                lstOrdenes.Items.Add($"{o.OrigenId} -> {o.DestinoId} ({o.Tropas})");
        }

        private class ComboItem
        {
            public string Id { get; }
            public string Name { get; }
            public ComboItem(string id, string name) { Id = id; Name = name; }
            public override string ToString() => Name + " (" + Id + ")";
        }
    }
}
