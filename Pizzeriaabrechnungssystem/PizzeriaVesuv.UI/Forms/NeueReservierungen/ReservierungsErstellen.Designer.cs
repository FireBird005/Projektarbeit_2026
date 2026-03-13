
namespace Pizzeriaabrechnungssystem.Forms.NeueReservierungen
{
    partial class ReservierungsErstellen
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
            this.label6 = new System.Windows.Forms.Label();
            this.btnResAbbrechen = new System.Windows.Forms.Button();
            this.btnResSpeichern = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblResGast = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbTisch = new System.Windows.Forms.ComboBox();
            this.cmbSlot = new System.Windows.Forms.ComboBox();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.numberpersonenanzahl = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(22, 302);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 18);
            this.label6.TabIndex = 47;
            this.label6.Text = "Tisch:";
            // 
            // btnResAbbrechen
            // 
            this.btnResAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnResAbbrechen.Location = new System.Drawing.Point(26, 442);
            this.btnResAbbrechen.Name = "btnResAbbrechen";
            this.btnResAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnResAbbrechen.TabIndex = 46;
            this.btnResAbbrechen.Text = "Abbruch";
            this.btnResAbbrechen.UseVisualStyleBackColor = true;
            this.btnResAbbrechen.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // btnResSpeichern
            // 
            this.btnResSpeichern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnResSpeichern.Location = new System.Drawing.Point(327, 442);
            this.btnResSpeichern.Name = "btnResSpeichern";
            this.btnResSpeichern.Size = new System.Drawing.Size(145, 30);
            this.btnResSpeichern.TabIndex = 45;
            this.btnResSpeichern.Text = "Reservieren";
            this.btnResSpeichern.UseVisualStyleBackColor = true;
            this.btnResSpeichern.Click += new System.EventHandler(this.btnResSpeichern_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(22, 222);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 18);
            this.label5.TabIndex = 43;
            this.label5.Text = "Slot:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 18);
            this.label4.TabIndex = 41;
            this.label4.Text = "Datum: ";
            // 
            // lblResGast
            // 
            this.lblResGast.AutoSize = true;
            this.lblResGast.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblResGast.Location = new System.Drawing.Point(237, 146);
            this.lblResGast.Name = "lblResGast";
            this.lblResGast.Size = new System.Drawing.Size(100, 18);
            this.lblResGast.TabIndex = 40;
            this.lblResGast.Text = "(Automatisch)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(22, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 18);
            this.label2.TabIndex = 39;
            this.label2.Text = "Gast: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(228, 25);
            this.label1.TabIndex = 38;
            this.label1.Text = "Reservierung erstellen";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label7.Location = new System.Drawing.Point(22, 263);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 18);
            this.label7.TabIndex = 49;
            this.label7.Text = "Personanzahl: ";
            // 
            // cmbTisch
            // 
            this.cmbTisch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbTisch.FormattingEnabled = true;
            this.cmbTisch.Location = new System.Drawing.Point(241, 302);
            this.cmbTisch.Name = "cmbTisch";
            this.cmbTisch.Size = new System.Drawing.Size(231, 26);
            this.cmbTisch.TabIndex = 51;
            // 
            // cmbSlot
            // 
            this.cmbSlot.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbSlot.FormattingEnabled = true;
            this.cmbSlot.Location = new System.Drawing.Point(241, 219);
            this.cmbSlot.Name = "cmbSlot";
            this.cmbSlot.Size = new System.Drawing.Size(231, 26);
            this.cmbSlot.TabIndex = 52;
            this.cmbSlot.SelectedIndexChanged += new System.EventHandler(this.cmbSlot_SelectedIndexChanged);
            // 
            // dtpDatum
            // 
            this.dtpDatum.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.dtpDatum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDatum.Location = new System.Drawing.Point(241, 180);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(231, 20);
            this.dtpDatum.TabIndex = 53;
            this.dtpDatum.ValueChanged += new System.EventHandler(this.dtpDatum_ValueChanged);
            // 
            // numberpersonenanzahl
            // 
            this.numberpersonenanzahl.Location = new System.Drawing.Point(241, 261);
            this.numberpersonenanzahl.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numberpersonenanzahl.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numberpersonenanzahl.Name = "numberpersonenanzahl";
            this.numberpersonenanzahl.Size = new System.Drawing.Size(231, 20);
            this.numberpersonenanzahl.TabIndex = 72;
            this.numberpersonenanzahl.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numberpersonenanzahl.ValueChanged += new System.EventHandler(this.numberpersonenanzahl_ValueChanged);
            // 
            // ReservierungsErstellen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.numberpersonenanzahl);
            this.Controls.Add(this.dtpDatum);
            this.Controls.Add(this.cmbSlot);
            this.Controls.Add(this.cmbTisch);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnResAbbrechen);
            this.Controls.Add(this.btnResSpeichern);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblResGast);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ReservierungsErstellen";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.ReservierungsErstellen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.NumericUpDown numberpersonenanzahl;

        #endregion
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnResAbbrechen;
        private System.Windows.Forms.Button btnResSpeichern;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblResGast;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbTisch;
        private System.Windows.Forms.ComboBox cmbSlot;
        private System.Windows.Forms.DateTimePicker dtpDatum;
    }
}
