
namespace Pizzeriaabrechnungssystem.Forms.Tische
{
    partial class TischeVerwalten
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
            this.dgvTische = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBearbeitenTisch = new System.Windows.Forms.Button();
            this.btTischHinzufügen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTische)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTische
            // 
            this.dgvTische.AllowUserToResizeColumns = false;
            this.dgvTische.AllowUserToResizeRows = false;
            this.dgvTische.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTische.ColumnHeadersVisible = false;
            this.dgvTische.Location = new System.Drawing.Point(26, 228);
            this.dgvTische.Name = "dgvTische";
            this.dgvTische.RowHeadersVisible = false;
            this.dgvTische.Size = new System.Drawing.Size(1008, 479);
            this.dgvTische.TabIndex = 27;
            this.dgvTische.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTische_CellContentClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(26, 197);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 31);
            this.panel1.TabIndex = 28;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(154, 31);
            this.label6.TabIndex = 12;
            this.label6.Text = "Tisch ID";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(439, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(570, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Lage";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(154, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(285, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Personenanzahl";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 26);
            this.label3.TabIndex = 33;
            this.label3.Text = "Tische Verwalten";
            // 
            // btnBearbeitenTisch
            // 
            this.btnBearbeitenTisch.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnBearbeitenTisch.Location = new System.Drawing.Point(675, 141);
            this.btnBearbeitenTisch.Name = "btnBearbeitenTisch";
            this.btnBearbeitenTisch.Size = new System.Drawing.Size(172, 30);
            this.btnBearbeitenTisch.TabIndex = 30;
            this.btnBearbeitenTisch.Text = "Tisch Bearbeiten";
            this.btnBearbeitenTisch.UseVisualStyleBackColor = true;
            this.btnBearbeitenTisch.Click += new System.EventHandler(this.btnBearbeitenTisch_Click);
            // 
            // btTischHinzufügen
            // 
            this.btTischHinzufügen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btTischHinzufügen.Location = new System.Drawing.Point(862, 141);
            this.btTischHinzufügen.Name = "btTischHinzufügen";
            this.btTischHinzufügen.Size = new System.Drawing.Size(172, 30);
            this.btTischHinzufügen.TabIndex = 34;
            this.btTischHinzufügen.Text = "Tisch Hinzufügen";
            this.btTischHinzufügen.UseVisualStyleBackColor = true;
            this.btTischHinzufügen.Click += new System.EventHandler(this.btTischHinzufügen_Click);
            // 
            // TischeVerwalten
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btTischHinzufügen);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnBearbeitenTisch);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvTische);
            this.Name = "TischeVerwalten";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.TischeBearbeiten_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTische)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvTische;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBearbeitenTisch;
        private System.Windows.Forms.Button btTischHinzufügen;
    }
}
