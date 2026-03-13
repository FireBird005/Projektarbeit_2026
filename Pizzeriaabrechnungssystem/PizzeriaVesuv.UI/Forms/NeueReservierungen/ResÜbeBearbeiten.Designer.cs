
namespace Pizzeriaabrechnungssystem.Forms.NeueReservierungen
{
    partial class ResÜbeBearbeiten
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
            this.btnResAbbrechen = new System.Windows.Forms.Button();
            this.btnResSpeichern = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.cmbSlot = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbTisch = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.lblResGast = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblReservierungID = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numberpersonenanzahl = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).BeginInit();
            this.SuspendLayout();
            // 
            // btnResAbbrechen
            // 
            this.btnResAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnResAbbrechen.Location = new System.Drawing.Point(26, 408);
            this.btnResAbbrechen.Name = "btnResAbbrechen";
            this.btnResAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnResAbbrechen.TabIndex = 55;
            this.btnResAbbrechen.Text = "Abbrechen";
            this.btnResAbbrechen.UseVisualStyleBackColor = true;
            this.btnResAbbrechen.Click += new System.EventHandler(this.btnResAbbrechen_Click);
            // 
            // btnResSpeichern
            // 
            this.btnResSpeichern.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnResSpeichern.Location = new System.Drawing.Point(370, 408);
            this.btnResSpeichern.Name = "btnResSpeichern";
            this.btnResSpeichern.Size = new System.Drawing.Size(122, 30);
            this.btnResSpeichern.TabIndex = 54;
            this.btnResSpeichern.Text = "Speichern";
            this.btnResSpeichern.UseVisualStyleBackColor = true;
            this.btnResSpeichern.Click += new System.EventHandler(this.btnResSpeichern_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(248, 25);
            this.label1.TabIndex = 49;
            this.label1.Text = "Reservierung bearbeiten";
            // 
            // dtpDatum
            // 
            this.dtpDatum.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.dtpDatum.CustomFormat = "dd.MM.yyyy";
            this.dtpDatum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDatum.Location = new System.Drawing.Point(261, 200);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(231, 20);
            this.dtpDatum.TabIndex = 70;
            // 
            // cmbSlot
            // 
            this.cmbSlot.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbSlot.FormattingEnabled = true;
            this.cmbSlot.Location = new System.Drawing.Point(261, 264);
            this.cmbSlot.Name = "cmbSlot";
            this.cmbSlot.Size = new System.Drawing.Size(231, 26);
            this.cmbSlot.TabIndex = 69;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(261, 231);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(231, 26);
            this.cmbStatus.TabIndex = 68;
            // 
            // cmbTisch
            // 
            this.cmbTisch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbTisch.FormattingEnabled = true;
            this.cmbTisch.Location = new System.Drawing.Point(261, 333);
            this.cmbTisch.Name = "cmbTisch";
            this.cmbTisch.Size = new System.Drawing.Size(231, 26);
            this.cmbTisch.TabIndex = 67;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label10.Location = new System.Drawing.Point(24, 336);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 18);
            this.label10.TabIndex = 65;
            this.label10.Text = "Tisch:";
            // 
            // lblResGast
            // 
            this.lblResGast.AutoSize = true;
            this.lblResGast.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblResGast.Location = new System.Drawing.Point(266, 172);
            this.lblResGast.Name = "lblResGast";
            this.lblResGast.Size = new System.Drawing.Size(0, 18);
            this.lblResGast.TabIndex = 64;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label7.Location = new System.Drawing.Point(23, 301);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 18);
            this.label7.TabIndex = 63;
            this.label7.Text = "Personenanzahl:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label3.Location = new System.Drawing.Point(24, 267);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 18);
            this.label3.TabIndex = 62;
            this.label3.Text = "Slot:";
            // 
            // lblReservierungID
            // 
            this.lblReservierungID.AutoSize = true;
            this.lblReservierungID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblReservierungID.Location = new System.Drawing.Point(188, 115);
            this.lblReservierungID.Name = "lblReservierungID";
            this.lblReservierungID.Size = new System.Drawing.Size(0, 18);
            this.lblReservierungID.TabIndex = 61;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(23, 237);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 18);
            this.label6.TabIndex = 60;
            this.label6.Text = "Status:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(23, 202);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 18);
            this.label5.TabIndex = 59;
            this.label5.Text = "Datum:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(24, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 18);
            this.label4.TabIndex = 58;
            this.label4.Text = "Gast: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(23, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 18);
            this.label2.TabIndex = 57;
            this.label2.Text = "Reservierungs ID: ";
            // 
            // numberpersonenanzahl
            // 
            this.numberpersonenanzahl.Location = new System.Drawing.Point(261, 299);
            this.numberpersonenanzahl.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numberpersonenanzahl.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numberpersonenanzahl.Name = "numberpersonenanzahl";
            this.numberpersonenanzahl.Size = new System.Drawing.Size(231, 20);
            this.numberpersonenanzahl.TabIndex = 71;
            this.numberpersonenanzahl.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numberpersonenanzahl.ValueChanged += new System.EventHandler(this.numberpersonenanzahl_ValueChanged);
            // 
            // ResÜbeBearbeiten
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.numberpersonenanzahl);
            this.Controls.Add(this.dtpDatum);
            this.Controls.Add(this.cmbSlot);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbTisch);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblResGast);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblReservierungID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnResAbbrechen);
            this.Controls.Add(this.btnResSpeichern);
            this.Controls.Add(this.label1);
            this.Name = "ResÜbeBearbeiten";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.ResÜbeBearbeiten_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.NumericUpDown numberpersonenanzahl;

        #endregion
        private System.Windows.Forms.Button btnResAbbrechen;
        private System.Windows.Forms.Button btnResSpeichern;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.ComboBox cmbSlot;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbTisch;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblResGast;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblReservierungID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
    }
}
