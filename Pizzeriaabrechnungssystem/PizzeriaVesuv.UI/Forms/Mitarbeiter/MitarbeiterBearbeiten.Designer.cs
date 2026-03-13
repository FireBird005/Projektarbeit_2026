
namespace Pizzeriaabrechnungssystem.Forms.Mitarbeiter
{
    partial class MitarbeiterBearbeiten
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
            this.lblMitarbeiterID = new System.Windows.Forms.Label();
            this.btnMitarbeiterAbbrechen = new System.Windows.Forms.Button();
            this.btnMitarbeiterSpeichern = new System.Windows.Forms.Button();
            this.tboxNachnameMitarbeiter = new System.Windows.Forms.TextBox();
            this.tboxVornameMitarbeiter = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.tbBereich = new System.Windows.Forms.TextBox();
            this.tbBenutzername = new System.Windows.Forms.TextBox();
            this.btnLoeschen = new System.Windows.Forms.Button();
            this.btnPasswort = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblMitarbeiterID
            // 
            this.lblMitarbeiterID.AutoSize = true;
            this.lblMitarbeiterID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblMitarbeiterID.Location = new System.Drawing.Point(65, 88);
            this.lblMitarbeiterID.Name = "lblMitarbeiterID";
            this.lblMitarbeiterID.Size = new System.Drawing.Size(0, 18);
            this.lblMitarbeiterID.TabIndex = 38;
            // 
            // btnMitarbeiterAbbrechen
            // 
            this.btnMitarbeiterAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnMitarbeiterAbbrechen.Location = new System.Drawing.Point(26, 408);
            this.btnMitarbeiterAbbrechen.Name = "btnMitarbeiterAbbrechen";
            this.btnMitarbeiterAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnMitarbeiterAbbrechen.TabIndex = 36;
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
            this.btnMitarbeiterSpeichern.TabIndex = 35;
            this.btnMitarbeiterSpeichern.Text = "Speichern";
            this.btnMitarbeiterSpeichern.UseVisualStyleBackColor = true;
            this.btnMitarbeiterSpeichern.Click += new System.EventHandler(this.btnMitarbeiterSpeichern_Click);
            // 
            // tboxNachnameMitarbeiter
            // 
            this.tboxNachnameMitarbeiter.Location = new System.Drawing.Point(241, 209);
            this.tboxNachnameMitarbeiter.Name = "tboxNachnameMitarbeiter";
            this.tboxNachnameMitarbeiter.Size = new System.Drawing.Size(187, 20);
            this.tboxNachnameMitarbeiter.TabIndex = 33;
            // 
            // tboxVornameMitarbeiter
            // 
            this.tboxVornameMitarbeiter.Location = new System.Drawing.Point(241, 181);
            this.tboxVornameMitarbeiter.Name = "tboxVornameMitarbeiter";
            this.tboxVornameMitarbeiter.Size = new System.Drawing.Size(187, 20);
            this.tboxVornameMitarbeiter.TabIndex = 32;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(22, 264);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(108, 18);
            this.label6.TabIndex = 31;
            this.label6.Text = "Benutzername:";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 18);
            this.label5.TabIndex = 30;
            this.label5.Text = "Nachname:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 18);
            this.label4.TabIndex = 29;
            this.label4.Text = "Vorname: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(22, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 18);
            this.label2.TabIndex = 28;
            this.label2.Text = "ID: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 18);
            this.label1.TabIndex = 27;
            this.label1.Text = "Mitarbeiter bearbeiten";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label7.Location = new System.Drawing.Point(22, 236);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 18);
            this.label7.TabIndex = 40;
            this.label7.Text = "Bereich:";
            // 
            // tbBereich
            // 
            this.tbBereich.Location = new System.Drawing.Point(241, 237);
            this.tbBereich.Name = "tbBereich";
            this.tbBereich.Size = new System.Drawing.Size(187, 20);
            this.tbBereich.TabIndex = 41;
            // 
            // tbBenutzername
            // 
            this.tbBenutzername.Location = new System.Drawing.Point(241, 265);
            this.tbBenutzername.Name = "tbBenutzername";
            this.tbBenutzername.Size = new System.Drawing.Size(187, 20);
            this.tbBenutzername.TabIndex = 42;
            // 
            // btnLoeschen
            // 
            this.btnLoeschen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnLoeschen.ForeColor = System.Drawing.Color.Red;
            this.btnLoeschen.Location = new System.Drawing.Point(338, 24);
            this.btnLoeschen.Name = "btnLoeschen";
            this.btnLoeschen.Size = new System.Drawing.Size(149, 30);
            this.btnLoeschen.TabIndex = 43;
            this.btnLoeschen.Text = "Mitarbeiter Löschen";
            this.btnLoeschen.UseVisualStyleBackColor = true;
            this.btnLoeschen.Click += new System.EventHandler(this.btnLoeschen_Click);
            // 
            // btnPasswort
            // 
            this.btnPasswort.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnPasswort.ForeColor = System.Drawing.Color.Black;
            this.btnPasswort.Location = new System.Drawing.Point(22, 294);
            this.btnPasswort.Name = "btnPasswort";
            this.btnPasswort.Size = new System.Drawing.Size(149, 30);
            this.btnPasswort.TabIndex = 44;
            this.btnPasswort.Text = "Passwort ändern";
            this.btnPasswort.UseVisualStyleBackColor = true;
            this.btnPasswort.Click += new System.EventHandler(this.button1_Click);
            // 
            // MitarbeiterBearbeiten
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnPasswort);
            this.Controls.Add(this.btnLoeschen);
            this.Controls.Add(this.tbBenutzername);
            this.Controls.Add(this.tbBereich);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lblMitarbeiterID);
            this.Controls.Add(this.btnMitarbeiterAbbrechen);
            this.Controls.Add(this.btnMitarbeiterSpeichern);
            this.Controls.Add(this.tboxNachnameMitarbeiter);
            this.Controls.Add(this.tboxVornameMitarbeiter);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "MitarbeiterBearbeiten";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.MitarbeiterBearbeiten_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnLoeschen;

        private System.Windows.Forms.TextBox tbBereich;
        private System.Windows.Forms.TextBox tbBenutzername;

        private System.Windows.Forms.Label label7;

        #endregion

        private System.Windows.Forms.Label lblMitarbeiterID;
        private System.Windows.Forms.Button btnMitarbeiterAbbrechen;
        private System.Windows.Forms.Button btnMitarbeiterSpeichern;
        private System.Windows.Forms.TextBox tboxNachnameMitarbeiter;
        private System.Windows.Forms.TextBox tboxVornameMitarbeiter;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPasswort;
    }
}
