
namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    partial class BearbeitenSpeisekarte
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
            this.dgvSpeisekarte = new System.Windows.Forms.DataGridView();
            this.btnBearbeitenSpeis = new System.Windows.Forms.Button();
            this.btnGastNeu = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tbsuchleiste = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAbbrechen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpeisekarte)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSpeisekarte
            // 
            this.dgvSpeisekarte.AllowUserToResizeColumns = false;
            this.dgvSpeisekarte.AllowUserToResizeRows = false;
            this.dgvSpeisekarte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSpeisekarte.ColumnHeadersVisible = false;
            this.dgvSpeisekarte.Location = new System.Drawing.Point(26, 201);
            this.dgvSpeisekarte.Name = "dgvSpeisekarte";
            this.dgvSpeisekarte.RowHeadersVisible = false;
            this.dgvSpeisekarte.Size = new System.Drawing.Size(1008, 479);
            this.dgvSpeisekarte.TabIndex = 3;
            this.dgvSpeisekarte.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSpeisekarte_CellContentClick);
            // 
            // btnBearbeitenSpeis
            // 
            this.btnBearbeitenSpeis.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnBearbeitenSpeis.Location = new System.Drawing.Point(632, 114);
            this.btnBearbeitenSpeis.Name = "btnBearbeitenSpeis";
            this.btnBearbeitenSpeis.Size = new System.Drawing.Size(172, 30);
            this.btnBearbeitenSpeis.TabIndex = 22;
            this.btnBearbeitenSpeis.Text = "Speise Bearbeiten";
            this.btnBearbeitenSpeis.UseVisualStyleBackColor = true;
            this.btnBearbeitenSpeis.Click += new System.EventHandler(this.btnBearbeitenSpeis_Click);
            // 
            // btnGastNeu
            // 
            this.btnGastNeu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnGastNeu.Location = new System.Drawing.Point(810, 114);
            this.btnGastNeu.Name = "btnGastNeu";
            this.btnGastNeu.Size = new System.Drawing.Size(225, 30);
            this.btnGastNeu.TabIndex = 23;
            this.btnGastNeu.Text = "Neue Speise hinzufügen";
            this.btnGastNeu.UseVisualStyleBackColor = true;
            this.btnGastNeu.Click += new System.EventHandler(this.btnGastNeu_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(28, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 18);
            this.label2.TabIndex = 25;
            this.label2.Text = "Suche:";
            // 
            // tbsuchleiste
            // 
            this.tbsuchleiste.Location = new System.Drawing.Point(95, 120);
            this.tbsuchleiste.Multiline = true;
            this.tbsuchleiste.Name = "tbsuchleiste";
            this.tbsuchleiste.Size = new System.Drawing.Size(389, 21);
            this.tbsuchleiste.TabIndex = 24;
            this.tbsuchleiste.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(26, 170);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 31);
            this.panel1.TabIndex = 26;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 31);
            this.label6.TabIndex = 12;
            this.label6.Text = "ID";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(534, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(475, 31);
            this.label1.TabIndex = 11;
            this.label1.Text = "Beschreibung";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(368, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Preis";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(97, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(271, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Menübezeichnung";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(227, 25);
            this.label3.TabIndex = 27;
            this.label3.Text = "Speisekarte Verwalten";
            // 
            // btnAbbrechen
            // 
            this.btnAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnAbbrechen.Location = new System.Drawing.Point(26, 698);
            this.btnAbbrechen.Name = "btnAbbrechen";
            this.btnAbbrechen.Size = new System.Drawing.Size(137, 43);
            this.btnAbbrechen.TabIndex = 40;
            this.btnAbbrechen.Text = "Abbrechen";
            this.btnAbbrechen.UseVisualStyleBackColor = true;
            this.btnAbbrechen.Click += new System.EventHandler(this.btnAbbrechen_Click);
            // 
            // BearbeitenSpeisekarte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAbbrechen);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbsuchleiste);
            this.Controls.Add(this.btnGastNeu);
            this.Controls.Add(this.btnBearbeitenSpeis);
            this.Controls.Add(this.dgvSpeisekarte);
            this.Name = "BearbeitenSpeisekarte";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.BearbeitenSpeisekarte_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSpeisekarte)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSpeisekarte;
        private System.Windows.Forms.Button btnBearbeitenSpeis;
        private System.Windows.Forms.Button btnGastNeu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbsuchleiste;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnAbbrechen;
    }
}
