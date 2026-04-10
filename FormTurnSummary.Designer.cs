namespace MA3_Simulador
{
    partial class FormTurnSummary
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.ListBox lstChanges;
        private System.Windows.Forms.Button btnContinue;

        private void InitializeComponent()
        {
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.lstChanges = new System.Windows.Forms.ListBox();
            this.btnContinue = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.Location = new System.Drawing.Point(20, 20);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(192, 25);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Resumen del turno";
            // 
            // lstChanges
            // 
            this.lstChanges.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lstChanges.Location = new System.Drawing.Point(20, 60);
            this.lstChanges.Name = "lstChanges";
            this.lstChanges.Size = new System.Drawing.Size(610, 280);
            this.lstChanges.TabIndex = 1;
            // 
            // btnContinue
            // 
            this.btnContinue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnContinue.Location = new System.Drawing.Point(500, 350 - 50);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(130, 40);
            this.btnContinue.TabIndex = 2;
            this.btnContinue.Text = "Continuar";
            this.btnContinue.UseVisualStyleBackColor = true;
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // FormTurnSummary
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 420);
            this.Controls.Add(this.lblSummaryTitle);
            this.Controls.Add(this.lstChanges);
            this.Controls.Add(this.btnContinue);
            this.Name = "FormTurnSummary";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Resumen del turno";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
