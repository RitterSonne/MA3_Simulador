namespace MA3_Simulador
{
    partial class FormNewGame
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblPlayerName;
        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label lblTurns;
        private System.Windows.Forms.NumericUpDown nudTurns;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPlayerName = new System.Windows.Forms.Label();
            this.txtPlayerName = new System.Windows.Forms.TextBox();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.lblTurns = new System.Windows.Forms.Label();
            this.nudTurns = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudTurns)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPlayerName
            // 
            this.lblPlayerName.AutoSize = true;
            this.lblPlayerName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPlayerName.Location = new System.Drawing.Point(40, 40);
            this.lblPlayerName.Name = "lblPlayerName";
            this.lblPlayerName.Size = new System.Drawing.Size(170, 21);
            this.lblPlayerName.TabIndex = 0;
            this.lblPlayerName.Text = "Nombre del presidente:";
            // 
            // txtPlayerName
            // 
            this.txtPlayerName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPlayerName.Location = new System.Drawing.Point(220, 37);
            this.txtPlayerName.Name = "txtPlayerName";
            this.txtPlayerName.Size = new System.Drawing.Size(220, 29);
            this.txtPlayerName.TabIndex = 1;
            this.txtPlayerName.Text = "Presidente";
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDifficulty.Location = new System.Drawing.Point(40, 100);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(84, 21);
            this.lblDifficulty.TabIndex = 2;
            this.lblDifficulty.Text = "Dificultad:";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbDifficulty.Items.AddRange(new object[] {
            "Fácil",
            "Normal",
            "Difícil"});
            this.cmbDifficulty.Location = new System.Drawing.Point(220, 97);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(220, 29);
            this.cmbDifficulty.TabIndex = 3;
            this.cmbDifficulty.SelectedIndex = 1;
            // 
            // lblTurns
            // 
            this.lblTurns.AutoSize = true;
            this.lblTurns.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTurns.Location = new System.Drawing.Point(40, 160);
            this.lblTurns.Name = "lblTurns";
            this.lblTurns.Size = new System.Drawing.Size(123, 21);
            this.lblTurns.TabIndex = 4;
            this.lblTurns.Text = "Cantidad turnos:";
            // 
            // nudTurns
            // 
            this.nudTurns.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.nudTurns.Location = new System.Drawing.Point(220, 157);
            this.nudTurns.Minimum = 12;
            this.nudTurns.Maximum = 120;
            this.nudTurns.Value = 48;
            this.nudTurns.Name = "nudTurns";
            this.nudTurns.Size = new System.Drawing.Size(220, 29);
            this.nudTurns.TabIndex = 5;
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnStart.Location = new System.Drawing.Point(80, 250);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(150, 40);
            this.btnStart.TabIndex = 6;
            this.btnStart.Text = "Empezar";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnCancel.Location = new System.Drawing.Point(260, 250);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 40);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormNewGame
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 350);
            this.Controls.Add(this.lblPlayerName);
            this.Controls.Add(this.txtPlayerName);
            this.Controls.Add(this.lblDifficulty);
            this.Controls.Add(this.cmbDifficulty);
            this.Controls.Add(this.lblTurns);
            this.Controls.Add(this.nudTurns);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnCancel);
            this.Name = "FormNewGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nueva partida";
            ((System.ComponentModel.ISupportInitialize)(this.nudTurns)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();


            this.cmbPais = new System.Windows.Forms.ComboBox();
            this.cmbIdeologia = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // cmbPais
            // 
            this.cmbPais.FormattingEnabled = true;
            this.cmbPais.Location = new System.Drawing.Point(37, 32);
            this.cmbPais.Name = "cmbPais";
            this.cmbPais.Size = new System.Drawing.Size(121, 21);
            this.cmbPais.TabIndex = 0;
            // 
            // cmbIdeologia
            // 
            this.cmbIdeologia.FormattingEnabled = true;
            this.cmbIdeologia.Location = new System.Drawing.Point(37, 74);
            this.cmbIdeologia.Name = "cmbIdeologia";
            this.cmbIdeologia.Size = new System.Drawing.Size(121, 21);
            this.cmbIdeologia.TabIndex = 1;
            // 
            // FormNewGame
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.cmbIdeologia);
            this.Controls.Add(this.cmbPais);
            this.Name = "FormNewGame";
            this.ResumeLayout(false);
        }
    }
}
