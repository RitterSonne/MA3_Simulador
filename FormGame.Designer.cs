namespace MA3_Simulador
{
    partial class FormGame
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnNuevaPartida = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.btnAplicarDecision = new System.Windows.Forms.Button();
            this.ListadeEventoFuturos = new System.Windows.Forms.Label();
            this.listFEL = new System.Windows.Forms.ListBox();
            this.lblPais = new System.Windows.Forms.Label();
            this.lblTesoro = new System.Windows.Forms.Label();
            this.lblPoblacion = new System.Windows.Forms.Label();
            this.lblFelicidad = new System.Windows.Forms.Label();
            this.lblProduccion = new System.Windows.Forms.Label();
            this.listDecisiones = new System.Windows.Forms.ListBox();
            this.btnAvanzarTurno = new System.Windows.Forms.Button();
            this.btnVolverMenu = new System.Windows.Forms.Button();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.panelMenu.SuspendLayout();
            this.panelDashboard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.Controls.Add(this.btnNuevaPartida);
            this.panelMenu.Controls.Add(this.btnSalir);
            this.panelMenu.Location = new System.Drawing.Point(648, 79);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(800, 450);
            this.panelMenu.TabIndex = 0;
            this.panelMenu.Visible = false;
            // 
            // btnNuevaPartida
            // 
            this.btnNuevaPartida.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.btnNuevaPartida.Location = new System.Drawing.Point(300, 120);
            this.btnNuevaPartida.Name = "btnNuevaPartida";
            this.btnNuevaPartida.Size = new System.Drawing.Size(200, 60);
            this.btnNuevaPartida.TabIndex = 0;
            this.btnNuevaPartida.Text = "Nueva Partida";
            this.btnNuevaPartida.UseVisualStyleBackColor = true;
            this.btnNuevaPartida.Click += new System.EventHandler(this.btnNuevaPartida_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.btnSalir.Location = new System.Drawing.Point(300, 220);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(200, 60);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // panelDashboard
            // 
            this.panelDashboard.Controls.Add(this.btnAplicarDecision);
            this.panelDashboard.Controls.Add(this.ListadeEventoFuturos);
            this.panelDashboard.Controls.Add(this.listFEL);
            this.panelDashboard.Controls.Add(this.panelMenu);
            this.panelDashboard.Controls.Add(this.lblPais);
            this.panelDashboard.Controls.Add(this.lblTesoro);
            this.panelDashboard.Controls.Add(this.lblPoblacion);
            this.panelDashboard.Controls.Add(this.lblFelicidad);
            this.panelDashboard.Controls.Add(this.lblProduccion);
            this.panelDashboard.Controls.Add(this.listDecisiones);
            this.panelDashboard.Controls.Add(this.btnAvanzarTurno);
            this.panelDashboard.Controls.Add(this.btnVolverMenu);
            this.panelDashboard.Location = new System.Drawing.Point(0, 0);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Size = new System.Drawing.Size(800, 450);
            this.panelDashboard.TabIndex = 1;
            this.panelDashboard.Visible = false;
            // 
            // btnAplicarDecision
            // 
            this.btnAplicarDecision.Location = new System.Drawing.Point(34, 399);
            this.btnAplicarDecision.Name = "btnAplicarDecision";
            this.btnAplicarDecision.Size = new System.Drawing.Size(117, 23);
            this.btnAplicarDecision.TabIndex = 10;
            this.btnAplicarDecision.Text = "Aplicar Decision";
            this.btnAplicarDecision.UseVisualStyleBackColor = true;
            this.btnAplicarDecision.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btnAplicarDecision_MouseClick);
            // 
            // ListadeEventoFuturos
            // 
            this.ListadeEventoFuturos.AutoSize = true;
            this.ListadeEventoFuturos.Location = new System.Drawing.Point(31, 334);
            this.ListadeEventoFuturos.Name = "ListadeEventoFuturos";
            this.ListadeEventoFuturos.Size = new System.Drawing.Size(120, 13);
            this.ListadeEventoFuturos.TabIndex = 9;
            this.ListadeEventoFuturos.Text = "Lista de eventos futuros";
            // 
            // listFEL
            // 
            this.listFEL.FormattingEnabled = true;
            this.listFEL.Location = new System.Drawing.Point(34, 350);
            this.listFEL.Name = "listFEL";
            this.listFEL.Size = new System.Drawing.Size(258, 30);
            this.listFEL.TabIndex = 8;
            // 
            // lblPais
            // 
            this.lblPais.AutoSize = true;
            this.lblPais.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPais.Location = new System.Drawing.Point(30, 30);
            this.lblPais.Name = "lblPais";
            this.lblPais.Size = new System.Drawing.Size(67, 21);
            this.lblPais.TabIndex = 0;
            this.lblPais.Text = "País: ---";
            // 
            // lblTesoro
            // 
            this.lblTesoro.AutoSize = true;
            this.lblTesoro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTesoro.Location = new System.Drawing.Point(30, 70);
            this.lblTesoro.Name = "lblTesoro";
            this.lblTesoro.Size = new System.Drawing.Size(74, 19);
            this.lblTesoro.TabIndex = 1;
            this.lblTesoro.Text = "Tesoro: ---";
            // 
            // lblPoblacion
            // 
            this.lblPoblacion.AutoSize = true;
            this.lblPoblacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPoblacion.Location = new System.Drawing.Point(30, 100);
            this.lblPoblacion.Name = "lblPoblacion";
            this.lblPoblacion.Size = new System.Drawing.Size(92, 19);
            this.lblPoblacion.TabIndex = 2;
            this.lblPoblacion.Text = "Población: ---";
            // 
            // lblFelicidad
            // 
            this.lblFelicidad.AutoSize = true;
            this.lblFelicidad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFelicidad.Location = new System.Drawing.Point(30, 130);
            this.lblFelicidad.Name = "lblFelicidad";
            this.lblFelicidad.Size = new System.Drawing.Size(86, 19);
            this.lblFelicidad.TabIndex = 3;
            this.lblFelicidad.Text = "Felicidad: ---";
            // 
            // lblProduccion
            // 
            this.lblProduccion.AutoSize = true;
            this.lblProduccion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProduccion.Location = new System.Drawing.Point(30, 160);
            this.lblProduccion.Name = "lblProduccion";
            this.lblProduccion.Size = new System.Drawing.Size(102, 19);
            this.lblProduccion.TabIndex = 4;
            this.lblProduccion.Text = "Producción: ---";
            // 
            // listDecisiones
            // 
            this.listDecisiones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listDecisiones.FormattingEnabled = true;
            this.listDecisiones.ItemHeight = 17;
            this.listDecisiones.Location = new System.Drawing.Point(400, 30);
            this.listDecisiones.Name = "listDecisiones";
            this.listDecisiones.Size = new System.Drawing.Size(350, 293);
            this.listDecisiones.TabIndex = 5;
            this.listDecisiones.SelectedIndexChanged += new System.EventHandler(this.listDecisiones_SelectedIndexChanged);
            // 
            // btnAvanzarTurno
            // 
            this.btnAvanzarTurno.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAvanzarTurno.Location = new System.Drawing.Point(400, 350);
            this.btnAvanzarTurno.Name = "btnAvanzarTurno";
            this.btnAvanzarTurno.Size = new System.Drawing.Size(170, 40);
            this.btnAvanzarTurno.TabIndex = 6;
            this.btnAvanzarTurno.Text = "Avanzar Turno";
            this.btnAvanzarTurno.UseVisualStyleBackColor = true;
            this.btnAvanzarTurno.Click += new System.EventHandler(this.btnAvanzarTurno_Click);
            // 
            // btnVolverMenu
            // 
            this.btnVolverMenu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnVolverMenu.Location = new System.Drawing.Point(580, 350);
            this.btnVolverMenu.Name = "btnVolverMenu";
            this.btnVolverMenu.Size = new System.Drawing.Size(170, 40);
            this.btnVolverMenu.TabIndex = 7;
            this.btnVolverMenu.Text = "Volver al Menú";
            this.btnVolverMenu.UseVisualStyleBackColor = true;
            this.btnVolverMenu.Click += new System.EventHandler(this.btnVolverMenu_Click);
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            // 
            // FormGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelDashboard);
            this.Name = "FormGame";
            this.Text = "MA-President Simulator";
            this.panelMenu.ResumeLayout(false);
            this.panelDashboard.ResumeLayout(false);
            this.panelDashboard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        // Controles agregados manualmente
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnNuevaPartida;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.Label lblPais;
        private System.Windows.Forms.Label lblTesoro;
        private System.Windows.Forms.Label lblPoblacion;
        private System.Windows.Forms.Label lblFelicidad;
        private System.Windows.Forms.Label lblProduccion;
        private System.Windows.Forms.ListBox listDecisiones;
        private System.Windows.Forms.Button btnAvanzarTurno;
        private System.Windows.Forms.Button btnVolverMenu;

        // Additional controls referenced by FormGame.cs (declare here so partial class compiles)
        private System.Windows.Forms.TableLayoutPanel tblMapa;
        private System.Windows.Forms.ListBox lstResumenMapa;
        private System.Windows.Forms.Label lblPlayerTerritories;
        private System.Windows.Forms.Label lblPlayerTroops;
        private System.Windows.Forms.PictureBox picMapaMain;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitRight;
        private System.Windows.Forms.SplitContainer splitCenter;
        private System.Windows.Forms.ToolStripStatusLabel stsLastAction;
        private System.Windows.Forms.RichTextBox rtbNews;
        private System.Windows.Forms.TextBox txtPolicyDetails;
        private System.Windows.Forms.TabControl tabPolicies;
        private System.Windows.Forms.DataGridView gridEconomyPolicies;
        private System.Windows.Forms.DataGridView gridSocialPolicies;
        private System.Windows.Forms.DataGridView gridSecurityPolicies;
        private System.Windows.Forms.DataGridView gridForeignPolicies;
        private System.Windows.Forms.Label lblTurnDate;
        private System.Windows.Forms.Label lblApproval;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblPoliticalCapital;
        private System.Windows.Forms.ProgressBar pbInflation;
        private System.Windows.Forms.Label lblInflationValue;
        private System.Windows.Forms.ProgressBar pbUnemployment;
        private System.Windows.Forms.Label lblUnemploymentValue;
        private System.Windows.Forms.ProgressBar pbGDP;
        private System.Windows.Forms.Label lblGDPValue;
        private System.Windows.Forms.ProgressBar pbDebt;
        private System.Windows.Forms.Label lblDebtValue;
        private System.Windows.Forms.ProgressBar pbSecurity;
        private System.Windows.Forms.Label lblSecurityValue;
        private System.Windows.Forms.ProgressBar pbStability;
        private System.Windows.Forms.Label lblStabilityValue;
        private System.Windows.Forms.ListBox lstAlerts;
        private System.Windows.Forms.ToolStripStatusLabel stsGameState;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Label ListadeEventoFuturos;
        private System.Windows.Forms.ListBox listFEL;
        private System.Windows.Forms.Button btnAplicarDecision;
    }
}

