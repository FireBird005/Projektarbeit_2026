
namespace Pizzeriaabrechnungssystem.Forms
{
    partial class NeuBestellung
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
            this.btnZurück = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblGast = new System.Windows.Forms.Label();
            this.lblGesamtPreis = new System.Windows.Forms.Label();
            this.btnBestellen = new System.Windows.Forms.Button();
            this.flowPanelSpeisen = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnZurück
            // 
            this.btnZurück.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnZurück.Location = new System.Drawing.Point(13, 91);
            this.btnZurück.Name = "btnZurück";
            this.btnZurück.Size = new System.Drawing.Size(133, 39);
            this.btnZurück.TabIndex = 47;
            this.btnZurück.Text = "Zurück";
            this.btnZurück.UseVisualStyleBackColor = true;
            this.btnZurück.Click += new System.EventHandler(this.btnZurück_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblGast);
            this.panel1.Controls.Add(this.lblGesamtPreis);
            this.panel1.Controls.Add(this.btnBestellen);
            this.panel1.Controls.Add(this.btnZurück);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 616);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1069, 144);
            this.panel1.TabIndex = 49;
            // 
            // lblGast
            // 
            this.lblGast.AutoSize = true;
            this.lblGast.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblGast.Location = new System.Drawing.Point(9, 14);
            this.lblGast.Name = "lblGast";
            this.lblGast.Size = new System.Drawing.Size(113, 25);
            this.lblGast.TabIndex = 52;
            this.lblGast.Text = "GastName";
            // 
            // lblGesamtPreis
            // 
            this.lblGesamtPreis.AutoSize = true;
            this.lblGesamtPreis.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblGesamtPreis.Location = new System.Drawing.Point(608, 14);
            this.lblGesamtPreis.Name = "lblGesamtPreis";
            this.lblGesamtPreis.Size = new System.Drawing.Size(214, 25);
            this.lblGesamtPreis.TabIndex = 51;
            this.lblGesamtPreis.Text = " Gesamtpreis: 0 Euro";
            // 
            // btnBestellen
            // 
            this.btnBestellen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.btnBestellen.Location = new System.Drawing.Point(916, 91);
            this.btnBestellen.Name = "btnBestellen";
            this.btnBestellen.Size = new System.Drawing.Size(133, 39);
            this.btnBestellen.TabIndex = 48;
            this.btnBestellen.Text = "Bestellen";
            this.btnBestellen.UseVisualStyleBackColor = true;
            this.btnBestellen.Click += new System.EventHandler(this.btnBestellen_Click_1);
            // 
            // flowPanelSpeisen
            // 
            this.flowPanelSpeisen.AutoScroll = true;
            this.flowPanelSpeisen.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flowPanelSpeisen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPanelSpeisen.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowPanelSpeisen.Location = new System.Drawing.Point(0, 0);
            this.flowPanelSpeisen.Name = "flowPanelSpeisen";
            this.flowPanelSpeisen.Size = new System.Drawing.Size(1069, 616);
            this.flowPanelSpeisen.TabIndex = 50;
            this.flowPanelSpeisen.WrapContents = false;
            // 
            // NeuBestellung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowPanelSpeisen);
            this.Controls.Add(this.panel1);
            this.Name = "NeuBestellung";
            this.Size = new System.Drawing.Size(1069, 760);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button btnZurück;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowPanelSpeisen;
        private System.Windows.Forms.Button btnBestellen;
        private System.Windows.Forms.Label lblGesamtPreis;
        private System.Windows.Forms.Label lblGast;
    }
}
