
namespace Pizzeriaabrechnungssystem.Forms.Umsätze
{
    partial class GastUmsatzanalyse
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
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvRechnungenGast = new System.Windows.Forms.DataGridView();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.cmbTWM = new System.Windows.Forms.ComboBox();
            this.lblGastID = new System.Windows.Forms.Label();
            this.lblGastname = new System.Windows.Forms.Label();
            this.lblGesamtumsatz = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRechnungenGast)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(28, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 18);
            this.label2.TabIndex = 56;
            this.label2.Text = "Gast:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(27, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(291, 25);
            this.label1.TabIndex = 57;
            this.label1.Text = "Umsatzanalyse eines Gastes";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label3.Location = new System.Drawing.Point(28, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 58;
            this.label3.Text = "Gast ID:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Location = new System.Drawing.Point(42, 201);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(973, 31);
            this.panel1.TabIndex = 60;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label10.Location = new System.Drawing.Point(78, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(238, 31);
            this.label10.TabIndex = 69;
            this.label10.Text = "Mitarbeiter ";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(316, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(221, 31);
            this.label8.TabIndex = 14;
            this.label8.Text = "Tisch ID";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(537, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(436, 31);
            this.label5.TabIndex = 10;
            this.label5.Text = "Gesamtbetrag";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 31);
            this.label7.TabIndex = 8;
            this.label7.Text = "ID";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvRechnungenGast
            // 
            this.dgvRechnungenGast.AllowUserToResizeColumns = false;
            this.dgvRechnungenGast.AllowUserToResizeRows = false;
            this.dgvRechnungenGast.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRechnungenGast.ColumnHeadersVisible = false;
            this.dgvRechnungenGast.Location = new System.Drawing.Point(42, 232);
            this.dgvRechnungenGast.Name = "dgvRechnungenGast";
            this.dgvRechnungenGast.RowHeadersVisible = false;
            this.dgvRechnungenGast.Size = new System.Drawing.Size(973, 382);
            this.dgvRechnungenGast.TabIndex = 59;
            // 
            // dtpDatum
            // 
            this.dtpDatum.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.dtpDatum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDatum.Location = new System.Drawing.Point(543, 162);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(231, 20);
            this.dtpDatum.TabIndex = 63;
            this.dtpDatum.ValueChanged += new System.EventHandler(this.dtpDatum_ValueChanged);
            // 
            // cmbTWM
            // 
            this.cmbTWM.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbTWM.FormattingEnabled = true;
            this.cmbTWM.Location = new System.Drawing.Point(829, 158);
            this.cmbTWM.Name = "cmbTWM";
            this.cmbTWM.Size = new System.Drawing.Size(137, 26);
            this.cmbTWM.TabIndex = 64;
            this.cmbTWM.SelectedIndexChanged += new System.EventHandler(this.cmbTWM_SelectedIndexChanged);
            // 
            // lblGastID
            // 
            this.lblGastID.AutoSize = true;
            this.lblGastID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblGastID.Location = new System.Drawing.Point(124, 72);
            this.lblGastID.Name = "lblGastID";
            this.lblGastID.Size = new System.Drawing.Size(12, 18);
            this.lblGastID.TabIndex = 65;
            this.lblGastID.Text = " ";
            // 
            // lblGastname
            // 
            this.lblGastname.AutoSize = true;
            this.lblGastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblGastname.Location = new System.Drawing.Point(124, 109);
            this.lblGastname.Name = "lblGastname";
            this.lblGastname.Size = new System.Drawing.Size(12, 18);
            this.lblGastname.TabIndex = 66;
            this.lblGastname.Text = " ";
            // 
            // lblGesamtumsatz
            // 
            this.lblGesamtumsatz.AutoSize = true;
            this.lblGesamtumsatz.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblGesamtumsatz.Location = new System.Drawing.Point(565, 10);
            this.lblGesamtumsatz.Name = "lblGesamtumsatz";
            this.lblGesamtumsatz.Size = new System.Drawing.Size(12, 18);
            this.lblGesamtumsatz.TabIndex = 68;
            this.lblGesamtumsatz.Text = " ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label11.Location = new System.Drawing.Point(413, 10);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(114, 18);
            this.label11.TabIndex = 67;
            this.label11.Text = "Gesamtumsatz:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.YellowGreen;
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.lblGesamtumsatz);
            this.panel2.Location = new System.Drawing.Point(0, 652);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1069, 41);
            this.panel2.TabIndex = 69;
            // 
            // GastUmsatzanalyse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblGastname);
            this.Controls.Add(this.lblGastID);
            this.Controls.Add(this.cmbTWM);
            this.Controls.Add(this.dtpDatum);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvRechnungenGast);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Name = "GastUmsatzanalyse";
            this.Size = new System.Drawing.Size(1069, 693);
            this.Load += new System.EventHandler(this.GastUmsatzanalyse_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRechnungenGast)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvRechnungenGast;
        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmbTWM;
        private System.Windows.Forms.Label lblGastID;
        private System.Windows.Forms.Label lblGastname;
        private System.Windows.Forms.Label lblGesamtumsatz;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel2;
    }
}
