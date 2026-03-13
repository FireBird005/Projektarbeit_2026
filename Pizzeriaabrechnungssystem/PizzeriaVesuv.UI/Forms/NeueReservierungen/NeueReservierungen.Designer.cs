
namespace Pizzeriaabrechnungssystem
{
    partial class NeueReservierungen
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
            this.btnReservierungenNeu = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvReservierungen = new System.Windows.Forms.DataGridView();
            this.btnReservBearbeiten = new System.Windows.Forms.Button();
            this.btnEinchecken = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservierungen)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(221, 25);
            this.label1.TabIndex = 14;
            this.label1.Text = "Neue Reservierungen";
            // 
            // btnReservierungenNeu
            // 
            this.btnReservierungenNeu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnReservierungenNeu.Location = new System.Drawing.Point(27, 703);
            this.btnReservierungenNeu.Name = "btnReservierungenNeu";
            this.btnReservierungenNeu.Size = new System.Drawing.Size(249, 30);
            this.btnReservierungenNeu.TabIndex = 16;
            this.btnReservierungenNeu.Text = "Neue Reservierung hinzufügen";
            this.btnReservierungenNeu.UseVisualStyleBackColor = true;
            this.btnReservierungenNeu.Click += new System.EventHandler(this.btnReservierungenNeu_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(27, 176);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1009, 31);
            this.panel1.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(315, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(122, 31);
            this.label8.TabIndex = 14;
            this.label8.Text = "Status";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(599, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 31);
            this.label2.TabIndex = 13;
            this.label2.Text = "Slot";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(850, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(159, 31);
            this.label7.TabIndex = 12;
            this.label7.Text = "Personenanzahl";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(727, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 31);
            this.label6.TabIndex = 11;
            this.label6.Text = "Tisch";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(437, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(162, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Datum";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(78, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(237, 31);
            this.label4.TabIndex = 9;
            this.label4.Text = "Gast";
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
            this.label3.Size = new System.Drawing.Size(78, 31);
            this.label3.TabIndex = 8;
            this.label3.Text = "ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvReservierungen
            // 
            this.dgvReservierungen.AllowUserToResizeColumns = false;
            this.dgvReservierungen.AllowUserToResizeRows = false;
            this.dgvReservierungen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservierungen.ColumnHeadersVisible = false;
            this.dgvReservierungen.Location = new System.Drawing.Point(27, 206);
            this.dgvReservierungen.Name = "dgvReservierungen";
            this.dgvReservierungen.RowHeadersVisible = false;
            this.dgvReservierungen.Size = new System.Drawing.Size(1008, 479);
            this.dgvReservierungen.TabIndex = 17;
            this.dgvReservierungen.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReservierungen_CellContentClick);
            // 
            // btnReservBearbeiten
            // 
            this.btnReservBearbeiten.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnReservBearbeiten.Location = new System.Drawing.Point(803, 703);
            this.btnReservBearbeiten.Name = "btnReservBearbeiten";
            this.btnReservBearbeiten.Size = new System.Drawing.Size(232, 30);
            this.btnReservBearbeiten.TabIndex = 19;
            this.btnReservBearbeiten.Text = "Reservierung bearbeiten";
            this.btnReservBearbeiten.UseVisualStyleBackColor = true;
            this.btnReservBearbeiten.Click += new System.EventHandler(this.btnReservStatus_Click);
            // 
            // btnEinchecken
            // 
            this.btnEinchecken.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnEinchecken.Location = new System.Drawing.Point(450, 703);
            this.btnEinchecken.Name = "btnEinchecken";
            this.btnEinchecken.Size = new System.Drawing.Size(176, 30);
            this.btnEinchecken.TabIndex = 22;
            this.btnEinchecken.Text = "Einchecken";
            this.btnEinchecken.UseVisualStyleBackColor = true;
            this.btnEinchecken.Click += new System.EventHandler(this.btnEinchecken_Click);
            // 
            // NeueReservierungen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnEinchecken);
            this.Controls.Add(this.btnReservBearbeiten);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvReservierungen);
            this.Controls.Add(this.btnReservierungenNeu);
            this.Controls.Add(this.label1);
            this.Name = "NeueReservierungen";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.NeueReservierungen_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservierungen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReservierungenNeu;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvReservierungen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnReservBearbeiten;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnEinchecken;
    }
}
