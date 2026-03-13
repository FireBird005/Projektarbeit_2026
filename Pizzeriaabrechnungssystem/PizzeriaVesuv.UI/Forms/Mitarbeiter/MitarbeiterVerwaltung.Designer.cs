
namespace Pizzeriaabrechnungssystem
{
    partial class MitarbeiterVerwaltung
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
            this.label2 = new System.Windows.Forms.Label();
            this.tbSuchleiste = new System.Windows.Forms.TextBox();
            this.btnMitarbeiterNeu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBearbeitenMitar = new System.Windows.Forms.Button();
            this.dgvMitarbeiter = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMitarbeiter)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(215, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Mitarbeiter Verwalten";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(28, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Suche:";
            // 
            // tbSuchleiste
            // 
            this.tbSuchleiste.Location = new System.Drawing.Point(95, 147);
            this.tbSuchleiste.Multiline = true;
            this.tbSuchleiste.Name = "tbSuchleiste";
            this.tbSuchleiste.Size = new System.Drawing.Size(389, 21);
            this.tbSuchleiste.TabIndex = 7;
            this.tbSuchleiste.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnMitarbeiterNeu
            // 
            this.btnMitarbeiterNeu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnMitarbeiterNeu.Location = new System.Drawing.Point(872, 140);
            this.btnMitarbeiterNeu.Name = "btnMitarbeiterNeu";
            this.btnMitarbeiterNeu.Size = new System.Drawing.Size(162, 30);
            this.btnMitarbeiterNeu.TabIndex = 12;
            this.btnMitarbeiterNeu.Text = "Neu hinzufügen";
            this.btnMitarbeiterNeu.UseVisualStyleBackColor = true;
            this.btnMitarbeiterNeu.Click += new System.EventHandler(this.btnMitarbeiterNeu_Click);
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
            this.panel1.Size = new System.Drawing.Size(1008, 31);
            this.panel1.TabIndex = 13;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(644, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(364, 31);
            this.label6.TabIndex = 11;
            this.label6.Text = "Bereich";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(373, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(271, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Nachname";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(96, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(277, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Vorname";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 31);
            this.label3.TabIndex = 8;
            this.label3.Text = "ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBearbeitenMitar
            // 
            this.btnBearbeitenMitar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnBearbeitenMitar.Location = new System.Drawing.Point(704, 140);
            this.btnBearbeitenMitar.Name = "btnBearbeitenMitar";
            this.btnBearbeitenMitar.Size = new System.Drawing.Size(162, 30);
            this.btnBearbeitenMitar.TabIndex = 14;
            this.btnBearbeitenMitar.Text = "Bearbeiten";
            this.btnBearbeitenMitar.UseVisualStyleBackColor = true;
            this.btnBearbeitenMitar.Click += new System.EventHandler(this.button1_Click);
            // 
            // dgvMitarbeiter
            // 
            this.dgvMitarbeiter.AllowUserToResizeColumns = false;
            this.dgvMitarbeiter.AllowUserToResizeRows = false;
            this.dgvMitarbeiter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMitarbeiter.ColumnHeadersVisible = false;
            this.dgvMitarbeiter.Location = new System.Drawing.Point(26, 228);
            this.dgvMitarbeiter.Name = "dgvMitarbeiter";
            this.dgvMitarbeiter.RowHeadersVisible = false;
            this.dgvMitarbeiter.Size = new System.Drawing.Size(1008, 479);
            this.dgvMitarbeiter.TabIndex = 15;
            // 
            // MitarbeiterVerwaltung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvMitarbeiter);
            this.Controls.Add(this.btnBearbeitenMitar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnMitarbeiterNeu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbSuchleiste);
            this.Controls.Add(this.label1);
            this.Name = "MitarbeiterVerwaltung";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.MitarbeiterVerwaltung_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMitarbeiter)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbSuchleiste;
        private System.Windows.Forms.Button btnMitarbeiterNeu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBearbeitenMitar;
        private System.Windows.Forms.DataGridView dgvMitarbeiter;
    }
}
