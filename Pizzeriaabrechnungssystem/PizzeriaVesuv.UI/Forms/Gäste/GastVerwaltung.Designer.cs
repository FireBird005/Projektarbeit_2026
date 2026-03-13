
namespace Pizzeriaabrechnungssystem
{
    partial class GastVerwaltung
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
            this.dgvGast = new System.Windows.Forms.DataGridView();
            this.tbsuchleiste = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGastNeu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBearbeitenGast = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGast)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gäste Verwalten";
            // 
            // dgvGast
            // 
            this.dgvGast.AllowUserToResizeColumns = false;
            this.dgvGast.AllowUserToResizeRows = false;
            this.dgvGast.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGast.ColumnHeadersVisible = false;
            this.dgvGast.Location = new System.Drawing.Point(26, 228);
            this.dgvGast.Name = "dgvGast";
            this.dgvGast.RowHeadersVisible = false;
            this.dgvGast.Size = new System.Drawing.Size(1008, 479);
            this.dgvGast.TabIndex = 2;
            this.dgvGast.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGast_CellContentClick);
            // 
            // tbsuchleiste
            // 
            this.tbsuchleiste.Location = new System.Drawing.Point(95, 147);
            this.tbsuchleiste.Multiline = true;
            this.tbsuchleiste.Name = "tbsuchleiste";
            this.tbsuchleiste.Size = new System.Drawing.Size(389, 21);
            this.tbsuchleiste.TabIndex = 3;
            this.tbsuchleiste.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(28, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Suche:";
            // 
            // btnGastNeu
            // 
            this.btnGastNeu.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGastNeu.Location = new System.Drawing.Point(872, 140);
            this.btnGastNeu.Name = "btnGastNeu";
            this.btnGastNeu.Size = new System.Drawing.Size(162, 30);
            this.btnGastNeu.TabIndex = 6;
            this.btnGastNeu.Text = "Neu hinzufügen";
            this.btnGastNeu.UseVisualStyleBackColor = true;
            this.btnGastNeu.Click += new System.EventHandler(this.btnNeu_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(26, 197);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 31);
            this.panel1.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(678, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(331, 31);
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
            this.label5.Location = new System.Drawing.Point(384, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(294, 31);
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
            this.label4.Location = new System.Drawing.Point(94, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(290, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Vorname";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 31);
            this.label3.TabIndex = 8;
            this.label3.Text = "ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBearbeitenGast
            // 
            this.btnBearbeitenGast.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnBearbeitenGast.Location = new System.Drawing.Point(704, 141);
            this.btnBearbeitenGast.Name = "btnBearbeitenGast";
            this.btnBearbeitenGast.Size = new System.Drawing.Size(162, 30);
            this.btnBearbeitenGast.TabIndex = 8;
            this.btnBearbeitenGast.Text = "Bearbeiten";
            this.btnBearbeitenGast.UseVisualStyleBackColor = true;
            this.btnBearbeitenGast.Click += new System.EventHandler(this.btnBearbeitenGast_Click);
            // 
            // GastVerwaltung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnBearbeitenGast);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnGastNeu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbsuchleiste);
            this.Controls.Add(this.dgvGast);
            this.Controls.Add(this.label1);
            this.Name = "GastVerwaltung";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.GastVerwaltung_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGast)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvGast;
        private System.Windows.Forms.TextBox tbsuchleiste;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGastNeu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnBearbeitenGast;
    }
}
