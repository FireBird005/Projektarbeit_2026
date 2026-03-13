
namespace Pizzeriaabrechnungssystem
{
    partial class btnGast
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
            this.label2 = new System.Windows.Forms.Label();
            this.btnGesamt = new System.Windows.Forms.Button();
            this.btnTisch = new System.Windows.Forms.Button();
            this.btnMitarbeiter = new System.Windows.Forms.Button();
            this.btnGast_ = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelUmsätze = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F);
            this.label2.Location = new System.Drawing.Point(26, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 26);
            this.label2.TabIndex = 28;
            this.label2.Text = "Umsätze";
            // 
            // btnGesamt
            // 
            this.btnGesamt.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGesamt.Location = new System.Drawing.Point(777, 21);
            this.btnGesamt.Name = "btnGesamt";
            this.btnGesamt.Size = new System.Drawing.Size(194, 32);
            this.btnGesamt.TabIndex = 31;
            this.btnGesamt.Text = "Gesamt";
            this.btnGesamt.UseVisualStyleBackColor = true;
            this.btnGesamt.Click += new System.EventHandler(this.btnGesamt_Click);
            // 
            // btnTisch
            // 
            this.btnTisch.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnTisch.Location = new System.Drawing.Point(577, 21);
            this.btnTisch.Name = "btnTisch";
            this.btnTisch.Size = new System.Drawing.Size(194, 32);
            this.btnTisch.TabIndex = 32;
            this.btnTisch.Text = "Tisch";
            this.btnTisch.UseVisualStyleBackColor = true;
            this.btnTisch.Click += new System.EventHandler(this.btnTisch_Click);
            // 
            // btnMitarbeiter
            // 
            this.btnMitarbeiter.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnMitarbeiter.Location = new System.Drawing.Point(377, 21);
            this.btnMitarbeiter.Name = "btnMitarbeiter";
            this.btnMitarbeiter.Size = new System.Drawing.Size(194, 32);
            this.btnMitarbeiter.TabIndex = 30;
            this.btnMitarbeiter.Text = "Mitarbeiter";
            this.btnMitarbeiter.UseVisualStyleBackColor = true;
            this.btnMitarbeiter.Click += new System.EventHandler(this.btnMitarbeiter_Click);
            // 
            // btnGast_
            // 
            this.btnGast_.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGast_.Location = new System.Drawing.Point(177, 21);
            this.btnGast_.Name = "btnGast_";
            this.btnGast_.Size = new System.Drawing.Size(194, 32);
            this.btnGast_.TabIndex = 29;
            this.btnGast_.Text = "Gast";
            this.btnGast_.UseVisualStyleBackColor = true;
            this.btnGast_.Click += new System.EventHandler(this.btnHaupt_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnGesamt);
            this.panel1.Controls.Add(this.btnMitarbeiter);
            this.panel1.Controls.Add(this.btnTisch);
            this.panel1.Controls.Add(this.btnGast_);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1069, 67);
            this.panel1.TabIndex = 33;
            // 
            // panelUmsätze
            // 
            this.panelUmsätze.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelUmsätze.Location = new System.Drawing.Point(0, 67);
            this.panelUmsätze.Name = "panelUmsätze";
            this.panelUmsätze.Size = new System.Drawing.Size(1069, 693);
            this.panelUmsätze.TabIndex = 34;
            this.panelUmsätze.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUmsätze_Paint);
            // 
            // btnGast
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelUmsätze);
            this.Controls.Add(this.panel1);
            this.Name = "btnGast";
            this.Size = new System.Drawing.Size(1069, 760);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGesamt;
        private System.Windows.Forms.Button btnTisch;
        private System.Windows.Forms.Button btnMitarbeiter;
        private System.Windows.Forms.Button btnGast_;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelUmsätze;
    }
}
