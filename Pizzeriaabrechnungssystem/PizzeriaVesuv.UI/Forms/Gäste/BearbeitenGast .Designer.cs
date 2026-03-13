
namespace Pizzeriaabrechnungssystem.Forms
{
    partial class BearbeitenGast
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
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tboxVornameGast = new System.Windows.Forms.TextBox();
            this.tboxNachnameGast = new System.Windows.Forms.TextBox();
            this.tboxTelefonnummerGast = new System.Windows.Forms.TextBox();
            this.btnGastAbbrechen = new System.Windows.Forms.Button();
            this.btnGastSpeichern = new System.Windows.Forms.Button();
            this.lblGastID = new System.Windows.Forms.Label();
            this.btnLoeschen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Gast bearbeiten";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(22, 247);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 18);
            this.label6.TabIndex = 19;
            this.label6.Text = "Telefonnummer:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 18);
            this.label5.TabIndex = 17;
            this.label5.Text = "Nachname:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 18);
            this.label4.TabIndex = 15;
            this.label4.Text = "Vorname: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(22, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 18);
            this.label2.TabIndex = 13;
            this.label2.Text = "ID: ";
            // 
            // tboxVornameGast
            // 
            this.tboxVornameGast.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.tboxVornameGast.Location = new System.Drawing.Point(273, 173);
            this.tboxVornameGast.Name = "tboxVornameGast";
            this.tboxVornameGast.Size = new System.Drawing.Size(187, 24);
            this.tboxVornameGast.TabIndex = 20;
            // 
            // tboxNachnameGast
            // 
            this.tboxNachnameGast.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.tboxNachnameGast.Location = new System.Drawing.Point(273, 209);
            this.tboxNachnameGast.Name = "tboxNachnameGast";
            this.tboxNachnameGast.Size = new System.Drawing.Size(187, 24);
            this.tboxNachnameGast.TabIndex = 21;
            // 
            // tboxTelefonnummerGast
            // 
            this.tboxTelefonnummerGast.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.tboxTelefonnummerGast.Location = new System.Drawing.Point(273, 244);
            this.tboxTelefonnummerGast.Name = "tboxTelefonnummerGast";
            this.tboxTelefonnummerGast.Size = new System.Drawing.Size(187, 24);
            this.tboxTelefonnummerGast.TabIndex = 22;
            // 
            // btnGastAbbrechen
            // 
            this.btnGastAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnGastAbbrechen.Location = new System.Drawing.Point(26, 408);
            this.btnGastAbbrechen.Name = "btnGastAbbrechen";
            this.btnGastAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnGastAbbrechen.TabIndex = 24;
            this.btnGastAbbrechen.Text = "Abbrechen";
            this.btnGastAbbrechen.UseVisualStyleBackColor = true;
            this.btnGastAbbrechen.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // btnGastSpeichern
            // 
            this.btnGastSpeichern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnGastSpeichern.Location = new System.Drawing.Point(338, 408);
            this.btnGastSpeichern.Name = "btnGastSpeichern";
            this.btnGastSpeichern.Size = new System.Drawing.Size(122, 30);
            this.btnGastSpeichern.TabIndex = 23;
            this.btnGastSpeichern.Text = "Speichern";
            this.btnGastSpeichern.UseVisualStyleBackColor = true;
            this.btnGastSpeichern.Click += new System.EventHandler(this.btnGastSpeichern_Click);
            // 
            // lblGastID
            // 
            this.lblGastID.AutoSize = true;
            this.lblGastID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblGastID.Location = new System.Drawing.Point(59, 88);
            this.lblGastID.Name = "lblGastID";
            this.lblGastID.Size = new System.Drawing.Size(0, 18);
            this.lblGastID.TabIndex = 26;
            // 
            // btnLoeschen
            // 
            this.btnLoeschen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnLoeschen.ForeColor = System.Drawing.Color.Red;
            this.btnLoeschen.Location = new System.Drawing.Point(338, 29);
            this.btnLoeschen.Name = "btnLoeschen";
            this.btnLoeschen.Size = new System.Drawing.Size(122, 30);
            this.btnLoeschen.TabIndex = 27;
            this.btnLoeschen.Text = "Gast Löschen";
            this.btnLoeschen.UseVisualStyleBackColor = true;
            this.btnLoeschen.Click += new System.EventHandler(this.btnLoeschen_Click);
            // 
            // BearbeitenGast
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnLoeschen);
            this.Controls.Add(this.lblGastID);
            this.Controls.Add(this.btnGastAbbrechen);
            this.Controls.Add(this.btnGastSpeichern);
            this.Controls.Add(this.tboxTelefonnummerGast);
            this.Controls.Add(this.tboxNachnameGast);
            this.Controls.Add(this.tboxVornameGast);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "BearbeitenGast";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.BearbeitenGast_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tboxVornameGast;
        private System.Windows.Forms.TextBox tboxNachnameGast;
        private System.Windows.Forms.TextBox tboxTelefonnummerGast;
        private System.Windows.Forms.Button btnGastAbbrechen;
        private System.Windows.Forms.Button btnGastSpeichern;
        private System.Windows.Forms.Label lblGastID;
        private System.Windows.Forms.Button btnLoeschen;
    }
}
