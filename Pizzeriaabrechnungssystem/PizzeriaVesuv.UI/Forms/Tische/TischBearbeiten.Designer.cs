
namespace Pizzeriaabrechnungssystem.Forms
{
    partial class TischBearbeiten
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
            this.lblTischID = new System.Windows.Forms.Label();
            this.btnTischAbbrechen = new System.Windows.Forms.Button();
            this.btnGastSpeichern = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbLage = new System.Windows.Forms.TextBox();
            this.numberpersonenanzahl = new System.Windows.Forms.NumericUpDown();
            this.btnLoeschen = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTischID
            // 
            this.lblTischID.AutoSize = true;
            this.lblTischID.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.lblTischID.Location = new System.Drawing.Point(117, 92);
            this.lblTischID.Name = "lblTischID";
            this.lblTischID.Size = new System.Drawing.Size(0, 19);
            this.lblTischID.TabIndex = 38;
            // 
            // btnTischAbbrechen
            // 
            this.btnTischAbbrechen.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnTischAbbrechen.Location = new System.Drawing.Point(25, 408);
            this.btnTischAbbrechen.Name = "btnTischAbbrechen";
            this.btnTischAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnTischAbbrechen.TabIndex = 36;
            this.btnTischAbbrechen.Text = "Abbrechen";
            this.btnTischAbbrechen.UseVisualStyleBackColor = true;
            this.btnTischAbbrechen.Click += new System.EventHandler(this.btnGastAbbrechen_Click);
            // 
            // btnGastSpeichern
            // 
            this.btnGastSpeichern.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.btnGastSpeichern.Location = new System.Drawing.Point(338, 408);
            this.btnGastSpeichern.Name = "btnGastSpeichern";
            this.btnGastSpeichern.Size = new System.Drawing.Size(122, 30);
            this.btnGastSpeichern.TabIndex = 35;
            this.btnGastSpeichern.Text = "Speichern";
            this.btnGastSpeichern.UseVisualStyleBackColor = true;
            this.btnGastSpeichern.Click += new System.EventHandler(this.btnGastSpeichern_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(23, 206);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 19);
            this.label5.TabIndex = 30;
            this.label5.Text = "Lage:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(21, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 19);
            this.label4.TabIndex = 29;
            this.label4.Text = "Personenanzahl: ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(23, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 19);
            this.label2.TabIndex = 28;
            this.label2.Text = "Tisch ID: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 26);
            this.label1.TabIndex = 27;
            this.label1.Text = "Tisch bearbeiten";
            // 
            // tbLage
            // 
            this.tbLage.Font = new System.Drawing.Font("MS Reference Sans Serif", 11.25F);
            this.tbLage.Location = new System.Drawing.Point(273, 203);
            this.tbLage.Name = "tbLage";
            this.tbLage.Size = new System.Drawing.Size(187, 26);
            this.tbLage.TabIndex = 39;
            // 
            // numberpersonenanzahl
            // 
            this.numberpersonenanzahl.Location = new System.Drawing.Point(273, 172);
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
            this.numberpersonenanzahl.Size = new System.Drawing.Size(187, 20);
            this.numberpersonenanzahl.TabIndex = 40;
            this.numberpersonenanzahl.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // btnLoeschen
            // 
            this.btnLoeschen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnLoeschen.ForeColor = System.Drawing.Color.Red;
            this.btnLoeschen.Location = new System.Drawing.Point(311, 86);
            this.btnLoeschen.Name = "btnLoeschen";
            this.btnLoeschen.Size = new System.Drawing.Size(149, 30);
            this.btnLoeschen.TabIndex = 44;
            this.btnLoeschen.Text = "Tisch Löschen";
            this.btnLoeschen.UseVisualStyleBackColor = true;
            this.btnLoeschen.Click += new System.EventHandler(this.btnLoeschen_Click);
            // 
            // TischBearbeiten
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnLoeschen);
            this.Controls.Add(this.numberpersonenanzahl);
            this.Controls.Add(this.tbLage);
            this.Controls.Add(this.lblTischID);
            this.Controls.Add(this.btnTischAbbrechen);
            this.Controls.Add(this.btnGastSpeichern);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "TischBearbeiten";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.TischBearbeiten_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numberpersonenanzahl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTischID;
        private System.Windows.Forms.Button btnTischAbbrechen;
        private System.Windows.Forms.Button btnGastSpeichern;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbLage;
        private System.Windows.Forms.NumericUpDown numberpersonenanzahl;
        private System.Windows.Forms.Button btnLoeschen;
    }
}
