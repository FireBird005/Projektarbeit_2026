
namespace Pizzeriaabrechnungssystem.Forms.Speisekarte
{
    partial class SpeiseBearbeiten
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
            this.btnAbbrechen = new System.Windows.Forms.Button();
            this.btnResWeiter = new System.Windows.Forms.Button();
            this.tbxPreis = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbxMenubez = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lblSpeiseID = new System.Windows.Forms.Label();
            this.rtbxBeschreibung = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label6.Location = new System.Drawing.Point(19, 260);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 18);
            this.label6.TabIndex = 44;
            this.label6.Text = "Beschreibung:";
            // 
            // btnAbbrechen
            // 
            this.btnAbbrechen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnAbbrechen.Location = new System.Drawing.Point(26, 497);
            this.btnAbbrechen.Name = "btnAbbrechen";
            this.btnAbbrechen.Size = new System.Drawing.Size(122, 30);
            this.btnAbbrechen.TabIndex = 43;
            this.btnAbbrechen.Text = "Abbrechen";
            this.btnAbbrechen.UseVisualStyleBackColor = true;
            this.btnAbbrechen.Click += new System.EventHandler(this.btnResZurück_Click);
            // 
            // btnResWeiter
            // 
            this.btnResWeiter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnResWeiter.Location = new System.Drawing.Point(485, 497);
            this.btnResWeiter.Name = "btnResWeiter";
            this.btnResWeiter.Size = new System.Drawing.Size(122, 30);
            this.btnResWeiter.TabIndex = 42;
            this.btnResWeiter.Text = "Speichern";
            this.btnResWeiter.UseVisualStyleBackColor = true;
            this.btnResWeiter.Click += new System.EventHandler(this.btnResWeiter_Click);
            // 
            // tbxPreis
            // 
            this.tbxPreis.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.tbxPreis.Location = new System.Drawing.Point(296, 222);
            this.tbxPreis.Name = "tbxPreis";
            this.tbxPreis.Size = new System.Drawing.Size(219, 24);
            this.tbxPreis.TabIndex = 41;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label5.Location = new System.Drawing.Point(23, 225);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 18);
            this.label5.TabIndex = 40;
            this.label5.Text = "Preis:";
            // 
            // tbxMenubez
            // 
            this.tbxMenubez.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.tbxMenubez.Location = new System.Drawing.Point(296, 185);
            this.tbxMenubez.Name = "tbxMenubez";
            this.tbxMenubez.Size = new System.Drawing.Size(219, 24);
            this.tbxMenubez.TabIndex = 39;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label4.Location = new System.Drawing.Point(22, 188);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 18);
            this.label4.TabIndex = 38;
            this.label4.Text = "Menübezeichnung: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(22, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 25);
            this.label1.TabIndex = 46;
            this.label1.Text = "Speise bearbeiten";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.label2.Location = new System.Drawing.Point(22, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 18);
            this.label2.TabIndex = 47;
            this.label2.Text = "Speise ID: ";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.button1.ForeColor = System.Drawing.Color.Red;
            this.button1.Location = new System.Drawing.Point(443, 30);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(164, 30);
            this.button1.TabIndex = 48;
            this.button1.Text = "Speise Löschen";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblSpeiseID
            // 
            this.lblSpeiseID.AutoSize = true;
            this.lblSpeiseID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.lblSpeiseID.Location = new System.Drawing.Point(133, 110);
            this.lblSpeiseID.Name = "lblSpeiseID";
            this.lblSpeiseID.Size = new System.Drawing.Size(0, 18);
            this.lblSpeiseID.TabIndex = 49;
            // 
            // rtbxBeschreibung
            // 
            this.rtbxBeschreibung.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.rtbxBeschreibung.Location = new System.Drawing.Point(296, 257);
            this.rtbxBeschreibung.Name = "rtbxBeschreibung";
            this.rtbxBeschreibung.Size = new System.Drawing.Size(291, 203);
            this.rtbxBeschreibung.TabIndex = 50;
            this.rtbxBeschreibung.Text = "";
            // 
            // SpeiseBearbeiten
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.rtbxBeschreibung);
            this.Controls.Add(this.lblSpeiseID);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnAbbrechen);
            this.Controls.Add(this.btnResWeiter);
            this.Controls.Add(this.tbxPreis);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbxMenubez);
            this.Controls.Add(this.label4);
            this.Name = "SpeiseBearbeiten";
            this.Size = new System.Drawing.Size(1069, 760);
            this.Load += new System.EventHandler(this.SpeisenBearbeiten_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnAbbrechen;
        private System.Windows.Forms.Button btnResWeiter;
        private System.Windows.Forms.TextBox tbxPreis;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbxMenubez;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblSpeiseID;
        private System.Windows.Forms.RichTextBox rtbxBeschreibung;
    }
}
