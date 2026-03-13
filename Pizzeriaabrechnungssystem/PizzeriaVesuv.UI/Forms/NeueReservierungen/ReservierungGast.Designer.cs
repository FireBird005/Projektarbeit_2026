
namespace Pizzeriaabrechnungssystem
{
    partial class ReservierungAdd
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
            this.btnWeiter = new System.Windows.Forms.Button();
            this.btnReservierenAbbrechen = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvGast = new System.Windows.Forms.DataGridView();
            this.btnResGastNeu = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbxSuchleiste = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGast)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(362, 26);
            this.label1.TabIndex = 14;
            this.label1.Text = "Gast für Reservierung auswählen";
            // 
            // btnWeiter
            // 
            this.btnWeiter.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnWeiter.Location = new System.Drawing.Point(902, 680);
            this.btnWeiter.Name = "btnWeiter";
            this.btnWeiter.Size = new System.Drawing.Size(137, 43);
            this.btnWeiter.TabIndex = 37;
            this.btnWeiter.Text = "Weiter";
            this.btnWeiter.UseVisualStyleBackColor = true;
            this.btnWeiter.Click += new System.EventHandler(this.btnReservieren_Click);
            // 
            // btnReservierenAbbrechen
            // 
            this.btnReservierenAbbrechen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnReservierenAbbrechen.Location = new System.Drawing.Point(27, 680);
            this.btnReservierenAbbrechen.Name = "btnReservierenAbbrechen";
            this.btnReservierenAbbrechen.Size = new System.Drawing.Size(137, 43);
            this.btnReservierenAbbrechen.TabIndex = 38;
            this.btnReservierenAbbrechen.Text = "Abbrechen";
            this.btnReservierenAbbrechen.UseVisualStyleBackColor = true;
            this.btnReservierenAbbrechen.Click += new System.EventHandler(this.btnReservierenAbbrechen_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(27, 153);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 31);
            this.panel1.TabIndex = 40;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(774, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(235, 31);
            this.label6.TabIndex = 11;
            this.label6.Text = "Telefon";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(435, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(339, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Nachname";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(96, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(339, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Vorname";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 31);
            this.label3.TabIndex = 8;
            this.label3.Text = "ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvGast
            // 
            this.dgvGast.AllowUserToResizeColumns = false;
            this.dgvGast.AllowUserToResizeRows = false;
            this.dgvGast.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGast.ColumnHeadersVisible = false;
            this.dgvGast.Location = new System.Drawing.Point(27, 184);
            this.dgvGast.Name = "dgvGast";
            this.dgvGast.RowHeadersVisible = false;
            this.dgvGast.Size = new System.Drawing.Size(1008, 479);
            this.dgvGast.TabIndex = 39;
            this.dgvGast.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGast_CellContentClick);
            // 
            // btnResGastNeu
            // 
            this.btnResGastNeu.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnResGastNeu.Location = new System.Drawing.Point(805, 108);
            this.btnResGastNeu.Name = "btnResGastNeu";
            this.btnResGastNeu.Size = new System.Drawing.Size(234, 30);
            this.btnResGastNeu.TabIndex = 41;
            this.btnResGastNeu.Text = "Neuen Gast hinzufügen";
            this.btnResGastNeu.UseVisualStyleBackColor = true;
            this.btnResGastNeu.Click += new System.EventHandler(this.btnGastNeu_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(23, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 19);
            this.label2.TabIndex = 43;
            this.label2.Text = "Suche:";
            // 
            // tbxSuchleiste
            // 
            this.tbxSuchleiste.Location = new System.Drawing.Point(90, 114);
            this.tbxSuchleiste.Multiline = true;
            this.tbxSuchleiste.Name = "tbxSuchleiste";
            this.tbxSuchleiste.Size = new System.Drawing.Size(389, 21);
            this.tbxSuchleiste.TabIndex = 42;
            this.tbxSuchleiste.TextChanged += new System.EventHandler(this.tbxSuchleiste_TextChanged);
            // 
            // ReservierungAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbxSuchleiste);
            this.Controls.Add(this.btnResGastNeu);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvGast);
            this.Controls.Add(this.btnReservierenAbbrechen);
            this.Controls.Add(this.btnWeiter);
            this.Controls.Add(this.label1);
            this.Name = "ReservierungAdd";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.ReservierungAdd_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGast)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnWeiter;
        private System.Windows.Forms.Button btnReservierenAbbrechen;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvGast;
        private System.Windows.Forms.Button btnResGastNeu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbxSuchleiste;
    }
}
