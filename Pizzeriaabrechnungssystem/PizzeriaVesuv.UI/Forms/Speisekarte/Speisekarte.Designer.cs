
namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    partial class Speisekarte
    {
        /// <summary> 
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Komponenten-Designer generierter Code

        /// <summary> 
        /// Erforderliche Methode für die Designerunterstützung. 
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnBearbeitenSpeis = new System.Windows.Forms.Button();
            this.panelSpeisekarte = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "Speisekarte";
            // 
            // btnBearbeitenSpeis
            // 
            this.btnBearbeitenSpeis.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnBearbeitenSpeis.Location = new System.Drawing.Point(879, 26);
            this.btnBearbeitenSpeis.Name = "btnBearbeitenSpeis";
            this.btnBearbeitenSpeis.Size = new System.Drawing.Size(162, 30);
            this.btnBearbeitenSpeis.TabIndex = 21;
            this.btnBearbeitenSpeis.Text = "Bearbeiten";
            this.btnBearbeitenSpeis.UseVisualStyleBackColor = true;
            this.btnBearbeitenSpeis.Click += new System.EventHandler(this.btnBearbeitenSpeis_Click);
            // 
            // panelSpeisekarte
            // 
            this.panelSpeisekarte.AutoScroll = true;
            this.panelSpeisekarte.Location = new System.Drawing.Point(27, 82);
            this.panelSpeisekarte.Name = "panelSpeisekarte";
            this.panelSpeisekarte.Size = new System.Drawing.Size(1014, 651);
            this.panelSpeisekarte.TabIndex = 22;
            this.panelSpeisekarte.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSpeisekarte_Paint);
            // 
            // Speisekarte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelSpeisekarte);
            this.Controls.Add(this.btnBearbeitenSpeis);
            this.Controls.Add(this.label1);
            this.Name = "Speisekarte";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.SpeisekarteVerwaltung_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBearbeitenSpeis;
        private System.Windows.Forms.FlowLayoutPanel panelSpeisekarte;
    }
}
