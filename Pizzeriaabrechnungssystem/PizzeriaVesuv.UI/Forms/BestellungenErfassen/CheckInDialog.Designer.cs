using System.ComponentModel;

namespace Pizzeriaabrechnungssystem.Forms
{
    partial class CheckInDialog
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label6 = new System.Windows.Forms.Label();
            this.btnGastAbbrechen = new System.Windows.Forms.Button();
            this.btnbestaetigen = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.lb4 = new System.Windows.Forms.Label();
            this.labelTitel = new System.Windows.Forms.Label();
            this.lbgastname = new System.Windows.Forms.Label();
            this.numberpersonenanzahl = new System.Windows.Forms.NumericUpDown();
            this.cmbTisch = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxMitarbeiter = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(29, 246);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 18);
            this.label6.TabIndex = 20;
            this.label6.Text = "Tisch:";
            // 
            // btnGastAbbrechen
            // 
            this.btnGastAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnGastAbbrechen.Location = new System.Drawing.Point(33, 407);
            this.btnGastAbbrechen.Name = "btnGastAbbrechen";
            this.btnGastAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnGastAbbrechen.TabIndex = 19;
            this.btnGastAbbrechen.Text = "Abbrechen";
            this.btnGastAbbrechen.UseVisualStyleBackColor = true;
            this.btnGastAbbrechen.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // btnbestaetigen
            // 
            this.btnbestaetigen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnbestaetigen.Location = new System.Drawing.Point(382, 407);
            this.btnbestaetigen.Name = "btnbestaetigen";
            this.btnbestaetigen.Size = new System.Drawing.Size(122, 30);
            this.btnbestaetigen.TabIndex = 18;
            this.btnbestaetigen.Text = "Bestätigen";
            this.btnbestaetigen.UseVisualStyleBackColor = true;
            this.btnbestaetigen.Click += new System.EventHandler(this.btnbestaetigen_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(29, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 18);
            this.label5.TabIndex = 16;
            this.label5.Text = "Personenanzahl:\r\n";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // lb4
            // 
            this.lb4.AutoSize = true;
            this.lb4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lb4.Location = new System.Drawing.Point(29, 175);
            this.lb4.Name = "lb4";
            this.lb4.Size = new System.Drawing.Size(44, 18);
            this.lb4.TabIndex = 14;
            this.lb4.Text = "Gast:";
            this.lb4.Click += new System.EventHandler(this.label4_Click);
            // 
            // labelTitel
            // 
            this.labelTitel.AutoSize = true;
            this.labelTitel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.labelTitel.Location = new System.Drawing.Point(29, 29);
            this.labelTitel.Name = "labelTitel";
            this.labelTitel.Size = new System.Drawing.Size(96, 25);
            this.labelTitel.TabIndex = 13;
            this.labelTitel.Text = "Check In\r\n";
            // 
            // lbgastname
            // 
            this.lbgastname.AutoSize = true;
            this.lbgastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lbgastname.Location = new System.Drawing.Point(273, 175);
            this.lbgastname.Name = "lbgastname";
            this.lbgastname.Size = new System.Drawing.Size(77, 18);
            this.lbgastname.TabIndex = 22;
            this.lbgastname.Text = "Gastname";
            // 
            // numberpersonenanzahl
            // 
            this.numberpersonenanzahl.Location = new System.Drawing.Point(273, 209);
            this.numberpersonenanzahl.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numberpersonenanzahl.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.numberpersonenanzahl.Name = "numberpersonenanzahl";
            this.numberpersonenanzahl.Size = new System.Drawing.Size(231, 20);
            this.numberpersonenanzahl.TabIndex = 73;
            this.numberpersonenanzahl.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numberpersonenanzahl.ValueChanged += new System.EventHandler(this.numberpersonenanzahl_ValueChanged);
            // 
            // cmbTisch
            // 
            this.cmbTisch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.cmbTisch.FormattingEnabled = true;
            this.cmbTisch.Location = new System.Drawing.Point(273, 238);
            this.cmbTisch.Name = "cmbTisch";
            this.cmbTisch.Size = new System.Drawing.Size(231, 26);
            this.cmbTisch.TabIndex = 74;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(29, 278);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 18);
            this.label2.TabIndex = 75;
            this.label2.Text = "Mitarbeiter:";
            // 
            // comboBoxMitarbeiter
            // 
            this.comboBoxMitarbeiter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.comboBoxMitarbeiter.FormattingEnabled = true;
            this.comboBoxMitarbeiter.Location = new System.Drawing.Point(273, 270);
            this.comboBoxMitarbeiter.Name = "comboBoxMitarbeiter";
            this.comboBoxMitarbeiter.Size = new System.Drawing.Size(231, 26);
            this.comboBoxMitarbeiter.TabIndex = 76;
            // 
            // CheckInDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.comboBoxMitarbeiter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbTisch);
            this.Controls.Add(this.numberpersonenanzahl);
            this.Controls.Add(this.lbgastname);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnGastAbbrechen);
            this.Controls.Add(this.btnbestaetigen);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lb4);
            this.Controls.Add(this.labelTitel);
            this.Name = "CheckInDialog";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.CheckInDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox comboBoxMitarbeiter;

        private System.Windows.Forms.ComboBox cmbTisch;
        private System.Windows.Forms.Label label2;

        private System.Windows.Forms.NumericUpDown numberpersonenanzahl;

        private System.Windows.Forms.Label lbgastname;

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnGastAbbrechen;
        private System.Windows.Forms.Button btnbestaetigen;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lb4;
        private System.Windows.Forms.Label labelTitel;

        #endregion
    }
}