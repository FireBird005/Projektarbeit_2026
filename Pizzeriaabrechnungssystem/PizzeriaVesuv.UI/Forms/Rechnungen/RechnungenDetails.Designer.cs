
namespace Pizzeriaabrechnungssystem.Forms.Rechnungen
{
    partial class RechnungenDetails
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
            this.Unused = new System.Windows.Forms.Panel();
            this.panelRechnung = new System.Windows.Forms.Panel();
            this.lblMitarbeiter = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblslot = new System.Windows.Forms.Label();
            this.lbldatum = new System.Windows.Forms.Label();
            this.lbltischid = new System.Windows.Forms.Label();
            this.lblgast = new System.Windows.Forms.Label();
            this.lblrechnungid = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnZurück = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblgesamtpreis = new System.Windows.Forms.Label();
            this.Bezahlt = new System.Windows.Forms.Label();
            this.panelGesamt = new System.Windows.Forms.Panel();
            this.flowBestellungen = new System.Windows.Forms.FlowLayoutPanel();
            this.Unused.SuspendLayout();
            this.panelRechnung.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelGesamt.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 25);
            this.label1.TabIndex = 23;
            this.label1.Text = "Rechung Details";
            // 
            // Unused
            // 
            this.Unused.Controls.Add(this.label1);
            this.Unused.Dock = System.Windows.Forms.DockStyle.Top;
            this.Unused.Location = new System.Drawing.Point(0, 0);
            this.Unused.Name = "Unused";
            this.Unused.Size = new System.Drawing.Size(1069, 88);
            this.Unused.TabIndex = 24;
            // 
            // panelRechnung
            // 
            this.panelRechnung.Controls.Add(this.lblMitarbeiter);
            this.panelRechnung.Controls.Add(this.label10);
            this.panelRechnung.Controls.Add(this.lblslot);
            this.panelRechnung.Controls.Add(this.lbldatum);
            this.panelRechnung.Controls.Add(this.lbltischid);
            this.panelRechnung.Controls.Add(this.lblgast);
            this.panelRechnung.Controls.Add(this.lblrechnungid);
            this.panelRechnung.Controls.Add(this.label7);
            this.panelRechnung.Controls.Add(this.label6);
            this.panelRechnung.Controls.Add(this.label5);
            this.panelRechnung.Controls.Add(this.label4);
            this.panelRechnung.Controls.Add(this.label3);
            this.panelRechnung.Controls.Add(this.label2);
            this.panelRechnung.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRechnung.Location = new System.Drawing.Point(0, 88);
            this.panelRechnung.Name = "panelRechnung";
            this.panelRechnung.Size = new System.Drawing.Size(1069, 217);
            this.panelRechnung.TabIndex = 25;
            // 
            // lblMitarbeiter
            // 
            this.lblMitarbeiter.AutoSize = true;
            this.lblMitarbeiter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblMitarbeiter.Location = new System.Drawing.Point(197, 154);
            this.lblMitarbeiter.Name = "lblMitarbeiter";
            this.lblMitarbeiter.Size = new System.Drawing.Size(77, 18);
            this.lblMitarbeiter.TabIndex = 31;
            this.lblMitarbeiter.Text = "Mitarbeiter";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label10.Location = new System.Drawing.Point(23, 154);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 18);
            this.label10.TabIndex = 30;
            this.label10.Text = "Mitarbeiter: ";
            // 
            // lblslot
            // 
            this.lblslot.AutoSize = true;
            this.lblslot.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblslot.Location = new System.Drawing.Point(197, 127);
            this.lblslot.Name = "lblslot";
            this.lblslot.Size = new System.Drawing.Size(34, 18);
            this.lblslot.TabIndex = 29;
            this.lblslot.Text = "Slot";
            // 
            // lbldatum
            // 
            this.lbldatum.AutoSize = true;
            this.lbldatum.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lbldatum.Location = new System.Drawing.Point(197, 98);
            this.lbldatum.Name = "lbldatum";
            this.lbldatum.Size = new System.Drawing.Size(52, 18);
            this.lbldatum.TabIndex = 28;
            this.lbldatum.Text = "Datum";
            // 
            // lbltischid
            // 
            this.lbltischid.AutoSize = true;
            this.lbltischid.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lbltischid.Location = new System.Drawing.Point(197, 70);
            this.lbltischid.Name = "lbltischid";
            this.lbltischid.Size = new System.Drawing.Size(62, 18);
            this.lbltischid.TabIndex = 27;
            this.lbltischid.Text = "Tisch ID";
            // 
            // lblgast
            // 
            this.lblgast.AutoSize = true;
            this.lblgast.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblgast.Location = new System.Drawing.Point(197, 42);
            this.lblgast.Name = "lblgast";
            this.lblgast.Size = new System.Drawing.Size(40, 18);
            this.lblgast.TabIndex = 26;
            this.lblgast.Text = "Gast";
            // 
            // lblrechnungid
            // 
            this.lblrechnungid.AutoSize = true;
            this.lblrechnungid.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblrechnungid.Location = new System.Drawing.Point(197, 14);
            this.lblrechnungid.Name = "lblrechnungid";
            this.lblrechnungid.Size = new System.Drawing.Size(93, 18);
            this.lblrechnungid.TabIndex = 25;
            this.lblrechnungid.Text = "Rechnung ID";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label7.Location = new System.Drawing.Point(22, 182);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 25);
            this.label7.TabIndex = 24;
            this.label7.Text = "Bestellung:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(23, 127);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 18);
            this.label6.TabIndex = 15;
            this.label6.Text = "Slot: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(23, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 18);
            this.label5.TabIndex = 14;
            this.label5.Text = "Datum: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(23, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 18);
            this.label4.TabIndex = 13;
            this.label4.Text = "Tisch ID:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label3.Location = new System.Drawing.Point(23, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 18);
            this.label3.TabIndex = 12;
            this.label3.Text = "Gast:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(23, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 18);
            this.label2.TabIndex = 11;
            this.label2.Text = "Rechnung ID:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnZurück);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 642);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1069, 118);
            this.panel1.TabIndex = 28;
            // 
            // btnZurück
            // 
            this.btnZurück.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnZurück.Location = new System.Drawing.Point(11, 71);
            this.btnZurück.Name = "btnZurück";
            this.btnZurück.Size = new System.Drawing.Size(143, 30);
            this.btnZurück.TabIndex = 37;
            this.btnZurück.Text = "Zurück";
            this.btnZurück.UseVisualStyleBackColor = true;
            this.btnZurück.Click += new System.EventHandler(this.btnZurück_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label8.Location = new System.Drawing.Point(23, 20);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 18);
            this.label8.TabIndex = 25;
            this.label8.Text = "Gesamtpreis:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label9.Location = new System.Drawing.Point(23, 59);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(61, 18);
            this.label9.TabIndex = 26;
            this.label9.Text = "Bezahlt:";
            // 
            // lblgesamtpreis
            // 
            this.lblgesamtpreis.AutoSize = true;
            this.lblgesamtpreis.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblgesamtpreis.Location = new System.Drawing.Point(197, 20);
            this.lblgesamtpreis.Name = "lblgesamtpreis";
            this.lblgesamtpreis.Size = new System.Drawing.Size(93, 18);
            this.lblgesamtpreis.TabIndex = 27;
            this.lblgesamtpreis.Text = "Gesamtpreis";
            // 
            // Bezahlt
            // 
            this.Bezahlt.AutoSize = true;
            this.Bezahlt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.Bezahlt.Location = new System.Drawing.Point(197, 59);
            this.Bezahlt.Name = "Bezahlt";
            this.Bezahlt.Size = new System.Drawing.Size(57, 18);
            this.Bezahlt.TabIndex = 28;
            this.Bezahlt.Text = "Bezahlt";
            // 
            // panelGesamt
            // 
            this.panelGesamt.Controls.Add(this.Bezahlt);
            this.panelGesamt.Controls.Add(this.lblgesamtpreis);
            this.panelGesamt.Controls.Add(this.label9);
            this.panelGesamt.Controls.Add(this.label8);
            this.panelGesamt.Location = new System.Drawing.Point(0, 535);
            this.panelGesamt.Name = "panelGesamt";
            this.panelGesamt.Size = new System.Drawing.Size(1069, 107);
            this.panelGesamt.TabIndex = 28;
            // 
            // flowBestellungen
            // 
            this.flowBestellungen.AutoScroll = true;
            this.flowBestellungen.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowBestellungen.Location = new System.Drawing.Point(0, 305);
            this.flowBestellungen.Name = "flowBestellungen";
            this.flowBestellungen.Size = new System.Drawing.Size(1069, 230);
            this.flowBestellungen.TabIndex = 26;
            this.flowBestellungen.WrapContents = false;
            // 
            // RechnungenDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelGesamt);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowBestellungen);
            this.Controls.Add(this.panelRechnung);
            this.Controls.Add(this.Unused);
            this.Name = "RechnungenDetails";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Unused.ResumeLayout(false);
            this.Unused.PerformLayout();
            this.panelRechnung.ResumeLayout(false);
            this.panelRechnung.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panelGesamt.ResumeLayout(false);
            this.panelGesamt.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel Unused;
        private System.Windows.Forms.Panel panelRechnung;
        private System.Windows.Forms.Label lblslot;
        private System.Windows.Forms.Label lbldatum;
        private System.Windows.Forms.Label lbltischid;
        private System.Windows.Forms.Label lblgast;
        private System.Windows.Forms.Label lblrechnungid;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnZurück;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblgesamtpreis;
        private System.Windows.Forms.Label Bezahlt;
        private System.Windows.Forms.Panel panelGesamt;
        private System.Windows.Forms.FlowLayoutPanel flowBestellungen;
        private System.Windows.Forms.Label lblMitarbeiter;
        private System.Windows.Forms.Label label10;
    }
}
