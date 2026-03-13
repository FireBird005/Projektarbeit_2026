
namespace Pizzeriaabrechnungssystem.Forms.Tische
{
    partial class TischHinzufügen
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
            this.btnGastAbbrechen = new System.Windows.Forms.Button();
            this.btnGastSpeichern = new System.Windows.Forms.Button();
            this.tbLage = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGastAbbrechen
            // 
            this.btnGastAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnGastAbbrechen.Location = new System.Drawing.Point(26, 445);
            this.btnGastAbbrechen.Name = "btnGastAbbrechen";
            this.btnGastAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnGastAbbrechen.TabIndex = 34;
            this.btnGastAbbrechen.Text = "Abbrechen";
            this.btnGastAbbrechen.UseVisualStyleBackColor = true;
            this.btnGastAbbrechen.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // btnGastSpeichern
            // 
            this.btnGastSpeichern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnGastSpeichern.Location = new System.Drawing.Point(338, 445);
            this.btnGastSpeichern.Name = "btnGastSpeichern";
            this.btnGastSpeichern.Size = new System.Drawing.Size(122, 30);
            this.btnGastSpeichern.TabIndex = 33;
            this.btnGastSpeichern.Text = "Speichern";
            this.btnGastSpeichern.UseVisualStyleBackColor = true;
            this.btnGastSpeichern.Click += new System.EventHandler(this.btnGastSpeichern_Click);
            // 
            // tbLage
            // 
            this.tbLage.Location = new System.Drawing.Point(241, 212);
            this.tbLage.Name = "tbLage";
            this.tbLage.Size = new System.Drawing.Size(187, 20);
            this.tbLage.TabIndex = 32;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 18);
            this.label5.TabIndex = 31;
            this.label5.Text = "Lage";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 183);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 18);
            this.label4.TabIndex = 29;
            this.label4.Text = "Personenanzahl";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label1.Location = new System.Drawing.Point(22, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 18);
            this.label1.TabIndex = 28;
            this.label1.Text = "Mitarbeiter hinzufügen";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(241, 185);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(187, 20);
            this.numericUpDown1.TabIndex = 35;
            this.numericUpDown1.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // TischHinzufügen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.btnGastAbbrechen);
            this.Controls.Add(this.btnGastSpeichern);
            this.Controls.Add(this.tbLage);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "TischHinzufügen";
            this.Size = new System.Drawing.Size(1069, 760);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnGastAbbrechen;
        private System.Windows.Forms.Button btnGastSpeichern;
        private System.Windows.Forms.TextBox tbLage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
    }
}
