
namespace Pizzeriaabrechnungssystem
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTischübersicht = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnRechnungen = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAbmelden = new System.Windows.Forms.Button();
            this.btnUmsaetze = new System.Windows.Forms.Button();
            this.btnNeueReservierungen = new System.Windows.Forms.Button();
            this.btnReservierungüberblick = new System.Windows.Forms.Button();
            this.btnSpeisekarte = new System.Windows.Forms.Button();
            this.btnMitarbeiter = new System.Windows.Forms.Button();
            this.btnTische = new System.Windows.Forms.Button();
            this.btnGäste = new System.Windows.Forms.Button();
            this.mySqlCommandBuilder1 = new MySqlConnector.MySqlCommandBuilder();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnEinstellungen = new System.Windows.Forms.Button();
            this.labelSlot = new System.Windows.Forms.Label();
            this.labelTime = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.mySqlCommandBuilder2 = new MySqlConnector.MySqlCommandBuilder();
            this.panelContent = new System.Windows.Forms.Panel();
            this.btnBestellungen = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel1.Controls.Add(this.btnBestellungen);
            this.panel1.Controls.Add(this.btnTischübersicht);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnRechnungen);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnAbmelden);
            this.panel1.Controls.Add(this.btnUmsaetze);
            this.panel1.Controls.Add(this.btnNeueReservierungen);
            this.panel1.Controls.Add(this.btnReservierungüberblick);
            this.panel1.Controls.Add(this.btnSpeisekarte);
            this.panel1.Controls.Add(this.btnMitarbeiter);
            this.panel1.Controls.Add(this.btnTische);
            this.panel1.Controls.Add(this.btnGäste);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 801);
            this.panel1.TabIndex = 0;
            // 
            // btnTischübersicht
            // 
            this.btnTischübersicht.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnTischübersicht.Location = new System.Drawing.Point(16, 467);
            this.btnTischübersicht.Name = "btnTischübersicht";
            this.btnTischübersicht.Size = new System.Drawing.Size(194, 32);
            this.btnTischübersicht.TabIndex = 15;
            this.btnTischübersicht.Text = "Tischübersicht";
            this.btnTischübersicht.UseVisualStyleBackColor = true;
            this.btnTischübersicht.Click += new System.EventHandler(this.btnTischübersicht_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(85, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 19);
            this.label4.TabIndex = 14;
            this.label4.Text = "logo";
            // 
            // btnRechnungen
            // 
            this.btnRechnungen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnRechnungen.Location = new System.Drawing.Point(16, 585);
            this.btnRechnungen.Name = "btnRechnungen";
            this.btnRechnungen.Size = new System.Drawing.Size(194, 32);
            this.btnRechnungen.TabIndex = 13;
            this.btnRechnungen.Text = "Rechnungen";
            this.btnRechnungen.UseVisualStyleBackColor = true;
            this.btnRechnungen.Click += new System.EventHandler(this.btnRechnungen_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label3.Location = new System.Drawing.Point(12, 563);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 19);
            this.label3.TabIndex = 12;
            this.label3.Text = "Finanzen";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(12, 407);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 19);
            this.label2.TabIndex = 11;
            this.label2.Text = "Tagesbetrieb";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label1.Location = new System.Drawing.Point(15, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 19);
            this.label1.TabIndex = 10;
            this.label1.Text = "Verwaltung";
            // 
            // btnAbmelden
            // 
            this.btnAbmelden.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnAbmelden.Location = new System.Drawing.Point(16, 762);
            this.btnAbmelden.Name = "btnAbmelden";
            this.btnAbmelden.Size = new System.Drawing.Size(197, 27);
            this.btnAbmelden.TabIndex = 8;
            this.btnAbmelden.Text = "Abmelden";
            this.btnAbmelden.UseVisualStyleBackColor = true;
            this.btnAbmelden.Click += new System.EventHandler(this.btnAbmelden_Click);
            // 
            // btnUmsaetze
            // 
            this.btnUmsaetze.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUmsaetze.Location = new System.Drawing.Point(16, 623);
            this.btnUmsaetze.Name = "btnUmsaetze";
            this.btnUmsaetze.Size = new System.Drawing.Size(194, 32);
            this.btnUmsaetze.TabIndex = 7;
            this.btnUmsaetze.Text = "Umsätze";
            this.btnUmsaetze.UseVisualStyleBackColor = true;
            this.btnUmsaetze.Click += new System.EventHandler(this.btnUmsaetze_Click);
            // 
            // btnNeueReservierungen
            // 
            this.btnNeueReservierungen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnNeueReservierungen.Location = new System.Drawing.Point(16, 429);
            this.btnNeueReservierungen.Name = "btnNeueReservierungen";
            this.btnNeueReservierungen.Size = new System.Drawing.Size(194, 32);
            this.btnNeueReservierungen.TabIndex = 5;
            this.btnNeueReservierungen.Text = "Reservierungen";
            this.btnNeueReservierungen.UseVisualStyleBackColor = true;
            this.btnNeueReservierungen.Click += new System.EventHandler(this.btnNeueReservierungen_Click);
            // 
            // btnReservierungüberblick
            // 
            this.btnReservierungüberblick.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnReservierungüberblick.Location = new System.Drawing.Point(19, 332);
            this.btnReservierungüberblick.Name = "btnReservierungüberblick";
            this.btnReservierungüberblick.Size = new System.Drawing.Size(194, 32);
            this.btnReservierungüberblick.TabIndex = 4;
            this.btnReservierungüberblick.Text = "Alle Reservierungen";
            this.btnReservierungüberblick.UseVisualStyleBackColor = true;
            this.btnReservierungüberblick.Click += new System.EventHandler(this.btnReservierungüberblick_Click);
            // 
            // btnSpeisekarte
            // 
            this.btnSpeisekarte.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnSpeisekarte.Location = new System.Drawing.Point(19, 294);
            this.btnSpeisekarte.Name = "btnSpeisekarte";
            this.btnSpeisekarte.Size = new System.Drawing.Size(194, 32);
            this.btnSpeisekarte.TabIndex = 3;
            this.btnSpeisekarte.Text = "Speisekarte";
            this.btnSpeisekarte.UseVisualStyleBackColor = true;
            this.btnSpeisekarte.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnMitarbeiter
            // 
            this.btnMitarbeiter.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnMitarbeiter.Location = new System.Drawing.Point(19, 218);
            this.btnMitarbeiter.Name = "btnMitarbeiter";
            this.btnMitarbeiter.Size = new System.Drawing.Size(194, 32);
            this.btnMitarbeiter.TabIndex = 2;
            this.btnMitarbeiter.Text = "Mitarbeiter";
            this.btnMitarbeiter.UseVisualStyleBackColor = true;
            this.btnMitarbeiter.Click += new System.EventHandler(this.btnMitarbeiter_Click);
            // 
            // btnTische
            // 
            this.btnTische.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnTische.Location = new System.Drawing.Point(19, 256);
            this.btnTische.Name = "btnTische";
            this.btnTische.Size = new System.Drawing.Size(194, 32);
            this.btnTische.TabIndex = 1;
            this.btnTische.Text = "Tische";
            this.btnTische.UseVisualStyleBackColor = true;
            this.btnTische.Click += new System.EventHandler(this.btnTische_Click);
            // 
            // btnGäste
            // 
            this.btnGäste.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGäste.Location = new System.Drawing.Point(19, 180);
            this.btnGäste.Name = "btnGäste";
            this.btnGäste.Size = new System.Drawing.Size(194, 32);
            this.btnGäste.TabIndex = 0;
            this.btnGäste.Text = "Gäste";
            this.btnGäste.UseVisualStyleBackColor = true;
            this.btnGäste.Click += new System.EventHandler(this.btnGäste_Click);
            // 
            // mySqlCommandBuilder1
            // 
            this.mySqlCommandBuilder1.DataAdapter = null;
            this.mySqlCommandBuilder1.QuotePrefix = "`";
            this.mySqlCommandBuilder1.QuoteSuffix = "`";
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panelTop.Controls.Add(this.btnEinstellungen);
            this.panelTop.Controls.Add(this.labelSlot);
            this.panelTop.Controls.Add(this.labelTime);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(233, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1069, 40);
            this.panelTop.TabIndex = 2;
            // 
            // btnEinstellungen
            // 
            this.btnEinstellungen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnEinstellungen.Location = new System.Drawing.Point(933, 6);
            this.btnEinstellungen.Name = "btnEinstellungen";
            this.btnEinstellungen.Size = new System.Drawing.Size(124, 28);
            this.btnEinstellungen.TabIndex = 16;
            this.btnEinstellungen.Text = "Einstellungen";
            this.btnEinstellungen.UseVisualStyleBackColor = true;
            this.btnEinstellungen.Click += new System.EventHandler(this.btnEinstellungen_Click);
            // 
            // labelSlot
            // 
            this.labelSlot.AutoSize = true;
            this.labelSlot.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.labelSlot.Location = new System.Drawing.Point(635, 9);
            this.labelSlot.Name = "labelSlot";
            this.labelSlot.Size = new System.Drawing.Size(52, 19);
            this.labelSlot.TabIndex = 14;
            this.labelSlot.Text = "(Slot)";
            // 
            // labelTime
            // 
            this.labelTime.AutoSize = true;
            this.labelTime.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.labelTime.Location = new System.Drawing.Point(235, 9);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(78, 19);
            this.labelTime.TabIndex = 0;
            this.labelTime.Text = "labelTime";
            this.labelTime.Click += new System.EventHandler(this.labelTime_Click);
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 1000;
            // 
            // mySqlCommandBuilder2
            // 
            this.mySqlCommandBuilder2.DataAdapter = null;
            this.mySqlCommandBuilder2.QuotePrefix = "`";
            this.mySqlCommandBuilder2.QuoteSuffix = "`";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelContent.Location = new System.Drawing.Point(233, 41);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1069, 760);
            this.panelContent.TabIndex = 1;
            this.panelContent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContent_Paint);
            // 
            // btnBestellungen
            // 
            this.btnBestellungen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnBestellungen.Location = new System.Drawing.Point(16, 505);
            this.btnBestellungen.Name = "btnBestellungen";
            this.btnBestellungen.Size = new System.Drawing.Size(194, 32);
            this.btnBestellungen.TabIndex = 16;
            this.btnBestellungen.Text = "Bestellungen";
            this.btnBestellungen.UseVisualStyleBackColor = true;
            this.btnBestellungen.Click += new System.EventHandler(this.btnBestellungen_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 801);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private MySqlConnector.MySqlCommandBuilder mySqlCommandBuilder1;
        private System.Windows.Forms.Button btnGäste;
        private System.Windows.Forms.Button btnTische;
        private System.Windows.Forms.Button btnMitarbeiter;
        private System.Windows.Forms.Button btnSpeisekarte;
        private System.Windows.Forms.Button btnAbmelden;
        private System.Windows.Forms.Button btnUmsaetze;
        private System.Windows.Forms.Button btnNeueReservierungen;
        private System.Windows.Forms.Button btnReservierungüberblick;
        private System.Windows.Forms.Button btnRechnungen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Timer Timer1;
        private MySqlConnector.MySqlCommandBuilder mySqlCommandBuilder2;
        private System.Windows.Forms.Label labelSlot;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnTischübersicht;
        private System.Windows.Forms.Button btnEinstellungen;
        private System.Windows.Forms.Button btnBestellungen;
    }
}