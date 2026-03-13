
namespace Pizzeriaabrechnungssystem.Forms.Tische
{
    partial class Tischübersicht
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
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvTische = new System.Windows.Forms.DataGridView();
            this.btnBestellung = new System.Windows.Forms.Button();
            this.btnPlatzieren = new System.Windows.Forms.Button();
            this.btnRechnung = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTische)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 25);
            this.label3.TabIndex = 38;
            this.label3.Text = "Tischübersicht";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(26, 165);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 31);
            this.panel1.TabIndex = 35;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(719, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(290, 31);
            this.label7.TabIndex = 14;
            this.label7.Text = "Lage";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(298, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 31);
            this.label1.TabIndex = 13;
            this.label1.Text = "Status";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 31);
            this.label6.TabIndex = 12;
            this.label6.Text = "Tisch ID";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(448, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(271, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Gast";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(119, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(179, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Personenanzahl";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvTische
            // 
            this.dgvTische.AllowUserToResizeColumns = false;
            this.dgvTische.AllowUserToResizeRows = false;
            this.dgvTische.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTische.ColumnHeadersVisible = false;
            this.dgvTische.Location = new System.Drawing.Point(26, 196);
            this.dgvTische.Name = "dgvTische";
            this.dgvTische.RowHeadersVisible = false;
            this.dgvTische.Size = new System.Drawing.Size(1008, 479);
            this.dgvTische.TabIndex = 34;
            this.dgvTische.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTische_CellContentClick);
            // 
            // btnBestellung
            // 
            this.btnBestellung.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnBestellung.Location = new System.Drawing.Point(417, 699);
            this.btnBestellung.Name = "btnBestellung";
            this.btnBestellung.Size = new System.Drawing.Size(213, 30);
            this.btnBestellung.TabIndex = 39;
            this.btnBestellung.Text = "Bestellung aufnehmen";
            this.btnBestellung.UseVisualStyleBackColor = true;
            this.btnBestellung.Click += new System.EventHandler(this.btnBestellung_Click);
            // 
            // btnPlatzieren
            // 
            this.btnPlatzieren.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnPlatzieren.Location = new System.Drawing.Point(26, 699);
            this.btnPlatzieren.Name = "btnPlatzieren";
            this.btnPlatzieren.Size = new System.Drawing.Size(213, 30);
            this.btnPlatzieren.TabIndex = 40;
            this.btnPlatzieren.Text = "Gäste platzieren";
            this.btnPlatzieren.UseVisualStyleBackColor = true;
            this.btnPlatzieren.Click += new System.EventHandler(this.btnPlatzieren_Click);
            // 
            // btnRechnung
            // 
            this.btnRechnung.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnRechnung.Location = new System.Drawing.Point(822, 699);
            this.btnRechnung.Name = "btnRechnung";
            this.btnRechnung.Size = new System.Drawing.Size(213, 30);
            this.btnRechnung.TabIndex = 41;
            this.btnRechnung.Text = "Rechnung";
            this.btnRechnung.UseVisualStyleBackColor = true;
            this.btnRechnung.Click += new System.EventHandler(this.btnRechnung_Click);
            // 
            // Tischübersicht
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnRechnung);
            this.Controls.Add(this.btnPlatzieren);
            this.Controls.Add(this.btnBestellung);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvTische);
            this.Name = "Tischübersicht";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.Tischübersicht_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTische)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvTische;
        private System.Windows.Forms.Button btnBestellung;
        private System.Windows.Forms.Button btnPlatzieren;
        private System.Windows.Forms.Button btnRechnung;
    }
}
