
namespace Pizzeriaabrechnungssystem.Forms.NeueReservierungen
{
    partial class ResNeuGast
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
            this.tbxTelefon = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnResZurück = new System.Windows.Forms.Button();
            this.btnResWeiter = new System.Windows.Forms.Button();
            this.tbxNachname = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbxVorname = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // tbxTelefon
            // 
            this.tbxTelefon.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbxTelefon.Location = new System.Drawing.Point(241, 237);
            this.tbxTelefon.Name = "tbxTelefon";
            this.tbxTelefon.Size = new System.Drawing.Size(187, 26);
            this.tbxTelefon.TabIndex = 37;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(22, 236);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(133, 19);
            this.label6.TabIndex = 36;
            this.label6.Text = "Telefonnummer:";
            // 
            // btnResZurück
            // 
            this.btnResZurück.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnResZurück.Location = new System.Drawing.Point(26, 442);
            this.btnResZurück.Name = "btnResZurück";
            this.btnResZurück.Size = new System.Drawing.Size(122, 30);
            this.btnResZurück.TabIndex = 35;
            this.btnResZurück.Text = "Abbrechen";
            this.btnResZurück.UseVisualStyleBackColor = true;
            this.btnResZurück.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // btnResWeiter
            // 
            this.btnResWeiter.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnResWeiter.Location = new System.Drawing.Point(367, 442);
            this.btnResWeiter.Name = "btnResWeiter";
            this.btnResWeiter.Size = new System.Drawing.Size(122, 30);
            this.btnResWeiter.TabIndex = 34;
            this.btnResWeiter.Text = "Weiter";
            this.btnResWeiter.UseVisualStyleBackColor = true;
            this.btnResWeiter.Click += new System.EventHandler(this.btnGastSpeichern_Click);
            // 
            // tbxNachname
            // 
            this.tbxNachname.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbxNachname.Location = new System.Drawing.Point(241, 209);
            this.tbxNachname.Name = "tbxNachname";
            this.tbxNachname.Size = new System.Drawing.Size(187, 26);
            this.tbxNachname.TabIndex = 33;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 208);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 19);
            this.label5.TabIndex = 32;
            this.label5.Text = "Nachname:";
            // 
            // tbxVorname
            // 
            this.tbxVorname.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbxVorname.Location = new System.Drawing.Point(241, 181);
            this.tbxVorname.Name = "tbxVorname";
            this.tbxVorname.Size = new System.Drawing.Size(187, 26);
            this.tbxVorname.TabIndex = 31;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 19);
            this.label4.TabIndex = 30;
            this.label4.Text = "Vorname: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(622, 26);
            this.label1.TabIndex = 27;
            this.label1.Text = "Fügen einen Gast hinzu um die Reservierung fortzusetzen";
            // 
            // ResNeuGast
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbxTelefon);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnResZurück);
            this.Controls.Add(this.btnResWeiter);
            this.Controls.Add(this.tbxNachname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbxVorname);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Name = "ResNeuGast";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.ResNeuGast_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox tbxTelefon;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnResZurück;
        private System.Windows.Forms.Button btnResWeiter;
        private System.Windows.Forms.TextBox tbxNachname;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbxVorname;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
    }
}
