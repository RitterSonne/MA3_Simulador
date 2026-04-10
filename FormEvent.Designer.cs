namespace MA3_Simulador
{
    partial class FormEvent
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
        private System.Windows.Forms.Label lblEventTitle;
        private System.Windows.Forms.RichTextBox rtbEventDescription;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnChoiceA;
        private System.Windows.Forms.Button btnChoiceB;
        private System.Windows.Forms.Button btnChoiceC;

        private void InitializeComponent()
        {
            this.lblEventTitle = new System.Windows.Forms.Label();
            this.rtbEventDescription = new System.Windows.Forms.RichTextBox();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnChoiceA = new System.Windows.Forms.Button();
            this.btnChoiceB = new System.Windows.Forms.Button();
            this.btnChoiceC = new System.Windows.Forms.Button();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEventTitle
            // 
            this.lblEventTitle.AutoSize = true;
            this.lblEventTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblEventTitle.Location = new System.Drawing.Point(20, 20);
            this.lblEventTitle.Name = "lblEventTitle";
            this.lblEventTitle.Size = new System.Drawing.Size(300, 25);
            this.lblEventTitle.TabIndex = 0;
            this.lblEventTitle.Text = "Evento: Noticia importante";
            // 
            // rtbEventDescription
            // 
            this.rtbEventDescription.Location = new System.Drawing.Point(20, 60);
            this.rtbEventDescription.Name = "rtbEventDescription";
            this.rtbEventDescription.ReadOnly = true;
            this.rtbEventDescription.Size = new System.Drawing.Size(610, 270);
            this.rtbEventDescription.TabIndex = 1;
            this.rtbEventDescription.Text = "Una noticia importante ha ocurrido. Aquí va la descripción del evento (dummy).";
            // 
            // panelButtons
            // 
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Height = 70;
            this.panelButtons.Location = new System.Drawing.Point(0, 350 - 70);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.TabIndex = 2;
            this.panelButtons.Controls.Add(this.btnChoiceA);
            this.panelButtons.Controls.Add(this.btnChoiceB);
            this.panelButtons.Controls.Add(this.btnChoiceC);
            // 
            // btnChoiceA
            // 
            this.btnChoiceA.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnChoiceA.Location = new System.Drawing.Point(110, 10);
            this.btnChoiceA.Name = "btnChoiceA";
            this.btnChoiceA.Size = new System.Drawing.Size(120, 40);
            this.btnChoiceA.TabIndex = 0;
            this.btnChoiceA.Text = "Opción A";
            this.btnChoiceA.UseVisualStyleBackColor = true;
            this.btnChoiceA.Click += new System.EventHandler(this.btnChoiceA_Click);
            // 
            // btnChoiceB
            // 
            this.btnChoiceB.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnChoiceB.Location = new System.Drawing.Point(260, 10);
            this.btnChoiceB.Name = "btnChoiceB";
            this.btnChoiceB.Size = new System.Drawing.Size(120, 40);
            this.btnChoiceB.TabIndex = 1;
            this.btnChoiceB.Text = "Opción B";
            this.btnChoiceB.UseVisualStyleBackColor = true;
            this.btnChoiceB.Click += new System.EventHandler(this.btnChoiceB_Click);
            // 
            // btnChoiceC
            // 
            this.btnChoiceC.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnChoiceC.Location = new System.Drawing.Point(410, 10);
            this.btnChoiceC.Name = "btnChoiceC";
            this.btnChoiceC.Size = new System.Drawing.Size(120, 40);
            this.btnChoiceC.TabIndex = 2;
            this.btnChoiceC.Text = "Opción C";
            this.btnChoiceC.UseVisualStyleBackColor = true;
            this.btnChoiceC.Click += new System.EventHandler(this.btnChoiceC_Click);
            // 
            // FormEvent
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 420);
            this.Controls.Add(this.lblEventTitle);
            this.Controls.Add(this.rtbEventDescription);
            this.Controls.Add(this.panelButtons);
            this.Name = "FormEvent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Evento";
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
