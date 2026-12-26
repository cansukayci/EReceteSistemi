namespace EReceteSistemi
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnHasta = new System.Windows.Forms.Button();
            this.btnRecete = new System.Windows.Forms.Button();
            this.btnLab = new System.Windows.Forms.Button();
            this.btnKararDestek = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(25, 60, 110);
            this.lblBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(480, 80);
            this.lblBaslik.Text = "E-Reçete, Tahlil ve Klinik Karar Destek Sistemi";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnHasta
            // 
            this.btnHasta.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHasta.ForeColor = System.Drawing.Color.White;
            this.btnHasta.Location = new System.Drawing.Point(110, 120);
            this.btnHasta.Name = "btnHasta";
            this.btnHasta.Size = new System.Drawing.Size(300, 50);
            this.btnHasta.Text = "Hasta / Doktor İşlemleri";
            this.btnHasta.UseVisualStyleBackColor = false;
            this.btnHasta.Click += new System.EventHandler(this.btnHasta_Click);
            // 
            // btnRecete
            // 
            this.btnRecete.BackColor = System.Drawing.Color.SeaGreen;
            this.btnRecete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRecete.ForeColor = System.Drawing.Color.White;
            this.btnRecete.Location = new System.Drawing.Point(110, 185);
            this.btnRecete.Name = "btnRecete";
            this.btnRecete.Size = new System.Drawing.Size(300, 50);
            this.btnRecete.Text = "Elektronik Reçete";
            this.btnRecete.UseVisualStyleBackColor = false;
            this.btnRecete.Click += new System.EventHandler(this.btnRecete_Click);
            // 
            // btnLab
            // 
            this.btnLab.BackColor = System.Drawing.Color.DarkOrange;
            this.btnLab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLab.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLab.ForeColor = System.Drawing.Color.White;
            this.btnLab.Location = new System.Drawing.Point(110, 250);
            this.btnLab.Name = "btnLab";
            this.btnLab.Size = new System.Drawing.Size(300, 50);
            this.btnLab.Text = "Laboratuvar";
            this.btnLab.UseVisualStyleBackColor = false;
            this.btnLab.Click += new System.EventHandler(this.btnLab_Click);
            // 
            // btnKararDestek
            // 
            this.btnKararDestek.BackColor = System.Drawing.Color.Firebrick;
            this.btnKararDestek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKararDestek.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKararDestek.ForeColor = System.Drawing.Color.White;
            this.btnKararDestek.Location = new System.Drawing.Point(110, 315);
            this.btnKararDestek.Name = "btnKararDestek";
            this.btnKararDestek.Size = new System.Drawing.Size(300, 50);
            this.btnKararDestek.Text = "Klinik Karar Destek";
            this.btnKararDestek.UseVisualStyleBackColor = false;
            this.btnKararDestek.Click += new System.EventHandler(this.btnKararDestek_Click);
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(520, 400);
            this.Controls.Add(this.btnKararDestek);
            this.Controls.Add(this.btnLab);
            this.Controls.Add(this.btnRecete);
            this.Controls.Add(this.btnHasta);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "E-Reçete Sistemi - Ana Menü";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnHasta;
        private System.Windows.Forms.Button btnRecete;
        private System.Windows.Forms.Button btnLab;
        private System.Windows.Forms.Button btnKararDestek;
    }
}