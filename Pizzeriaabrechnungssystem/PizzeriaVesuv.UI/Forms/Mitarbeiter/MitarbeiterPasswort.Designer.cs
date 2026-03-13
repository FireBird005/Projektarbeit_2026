
namespace Pizzeriaabrechnungssystem.Forms.Mitarbeiter
{
    partial class MitarbeiterPasswort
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
            this.btnMitarbeiterAbbrechen = new System.Windows.Forms.Button();
            this.btnMitarbeiterSpeichern = new System.Windows.Forms.Button();
            this.tboxNeuesPassword = new System.Windows.Forms.TextBox();
            this.tboxAltesPassword = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnMitarbeiterAbbrechen
            // 
            this.btnMitarbeiterAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnMitarbeiterAbbrechen.Location = new System.Drawing.Point(26, 408);
            this.btnMitarbeiterAbbrechen.Name = "btnMitarbeiterAbbrechen";
            this.btnMitarbeiterAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnMitarbeiterAbbrechen.TabIndex = 53;
            this.btnMitarbeiterAbbrechen.Text = "Abbrechen";
            this.btnMitarbeiterAbbrechen.UseVisualStyleBackColor = true;
            this.btnMitarbeiterAbbrechen.Click += new System.EventHandler(this.btnMitarbeiterAbbrechen_Click);
            // 
            // btnMitarbeiterSpeichern
            // 
            this.btnMitarbeiterSpeichern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnMitarbeiterSpeichern.Location = new System.Drawing.Point(338, 408);
            this.btnMitarbeiterSpeichern.Name = "btnMitarbeiterSpeichern";
            this.btnMitarbeiterSpeichern.Size = new System.Drawing.Size(122, 30);
            this.btnMitarbeiterSpeichern.TabIndex = 52;
            this.btnMitarbeiterSpeichern.Text = "Speichern";
            this.btnMitarbeiterSpeichern.UseVisualStyleBackColor = true;
            this.btnMitarbeiterSpeichern.Click += new System.EventHandler(this.btnMitarbeiterSpeichern_Click);
            // 
            // tboxNeuesPassword
            // 
            this.tboxNeuesPassword.Location = new System.Drawing.Point(241, 222);
            this.tboxNeuesPassword.Name = "tboxNeuesPassword";
            this.tboxNeuesPassword.Size = new System.Drawing.Size(187, 20);
            this.tboxNeuesPassword.TabIndex = 51;
            // 
            // tboxAltesPassword
            // 
            this.tboxAltesPassword.Location = new System.Drawing.Point(241, 181);
            this.tboxAltesPassword.Name = "tboxAltesPassword";
            this.tboxAltesPassword.Size = new System.Drawing.Size(187, 20);
            this.tboxAltesPassword.TabIndex = 50;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 18);
            this.label5.TabIndex = 48;
            this.label5.Text = "Neues Passwort:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 18);
            this.label4.TabIndex = 47;
            this.label4.Text = "Aktuelles Passwort:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 18);
            this.label1.TabIndex = 45;
            this.label1.Text = "Passwort ändern";
            // 
            // MitarbeiterPasswort
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnMitarbeiterAbbrechen);
            this.Controls.Add(this.btnMitarbeiterSpeichern);
            this.Controls.Add(this.tboxNeuesPassword);
            this.Controls.Add(this.tboxAltesPassword);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "MitarbeiterPasswort";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.MitarbeiterPasswort_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnMitarbeiterAbbrechen;
        private System.Windows.Forms.Button btnMitarbeiterSpeichern;
        private System.Windows.Forms.TextBox tboxNeuesPassword;
        private System.Windows.Forms.TextBox tboxAltesPassword;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
    }
}
