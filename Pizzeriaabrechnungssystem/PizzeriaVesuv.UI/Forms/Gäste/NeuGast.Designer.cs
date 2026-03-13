
namespace Pizzeriaabrechnungssystem
{
    partial class NeuGast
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tbvorname = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbnachname = new System.Windows.Forms.TextBox();
            this.btnGastSpeichern = new System.Windows.Forms.Button();
            this.btnGastAbbrechen = new System.Windows.Forms.Button();
            this.tbtelefonnummer = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "Gast hinzufügen";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 19);
            this.label4.TabIndex = 5;
            this.label4.Text = "Vorname: ";
            // 
            // tbvorname
            // 
            this.tbvorname.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbvorname.Location = new System.Drawing.Point(273, 173);
            this.tbvorname.Name = "tbvorname";
            this.tbvorname.Size = new System.Drawing.Size(187, 26);
            this.tbvorname.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 19);
            this.label5.TabIndex = 7;
            this.label5.Text = "Nachname:";
            // 
            // tbnachname
            // 
            this.tbnachname.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbnachname.Location = new System.Drawing.Point(273, 209);
            this.tbnachname.Name = "tbnachname";
            this.tbnachname.Size = new System.Drawing.Size(187, 26);
            this.tbnachname.TabIndex = 8;
            // 
            // btnGastSpeichern
            // 
            this.btnGastSpeichern.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGastSpeichern.Location = new System.Drawing.Point(338, 408);
            this.btnGastSpeichern.Name = "btnGastSpeichern";
            this.btnGastSpeichern.Size = new System.Drawing.Size(122, 30);
            this.btnGastSpeichern.TabIndex = 9;
            this.btnGastSpeichern.Text = "Speichern";
            this.btnGastSpeichern.UseVisualStyleBackColor = true;
            this.btnGastSpeichern.Click += new System.EventHandler(this.btnGastSpeichern_Click);
            // 
            // btnGastAbbrechen
            // 
            this.btnGastAbbrechen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGastAbbrechen.Location = new System.Drawing.Point(26, 408);
            this.btnGastAbbrechen.Name = "btnGastAbbrechen";
            this.btnGastAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnGastAbbrechen.TabIndex = 10;
            this.btnGastAbbrechen.Text = "Abbrechen";
            this.btnGastAbbrechen.UseVisualStyleBackColor = true;
            this.btnGastAbbrechen.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // tbtelefonnummer
            // 
            this.tbtelefonnummer.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbtelefonnummer.Location = new System.Drawing.Point(273, 244);
            this.tbtelefonnummer.Name = "tbtelefonnummer";
            this.tbtelefonnummer.Size = new System.Drawing.Size(187, 26);
            this.tbtelefonnummer.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(22, 247);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(133, 19);
            this.label6.TabIndex = 11;
            this.label6.Text = "Telefonnummer:";
            // 
            // NeuGast
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbtelefonnummer);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnGastAbbrechen);
            this.Controls.Add(this.btnGastSpeichern);
            this.Controls.Add(this.tbnachname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbvorname);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "NeuGast";
            this.Size = new System.Drawing.Size(1069, 760);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbvorname;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbnachname;
        private System.Windows.Forms.Button btnGastSpeichern;
        private System.Windows.Forms.Button btnGastAbbrechen;
        private System.Windows.Forms.TextBox tbtelefonnummer;
        private System.Windows.Forms.Label label6;
    }
}
