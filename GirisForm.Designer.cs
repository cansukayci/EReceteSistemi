
namespace EReceteSistemi
{
    partial class GirisForm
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
            lblBaslik = new Label();
            lblSicilNo = new Label();
            txtSicilNo = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.Location = new Point(23, 27);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(411, 53);
            lblBaslik.TabIndex = 6;
            lblBaslik.Text = "Doktor Girişi";
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSicilNo
            // 
            lblSicilNo.AutoSize = true;
            lblSicilNo.Location = new Point(46, 113);
            lblSicilNo.Name = "lblSicilNo";
            lblSicilNo.Size = new Size(63, 20);
            lblSicilNo.TabIndex = 5;
            lblSicilNo.Text = "Sicil No:";
            // 
            // txtSicilNo
            // 
            txtSicilNo.Location = new Point(160, 109);
            txtSicilNo.Margin = new Padding(3, 4, 3, 4);
            txtSicilNo.Name = "txtSicilNo";
            txtSicilNo.Size = new Size(251, 27);
            txtSicilNo.TabIndex = 4;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(46, 167);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(42, 20);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(160, 163);
            txtSifre.Margin = new Padding(3, 4, 3, 4);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(251, 27);
            txtSifre.TabIndex = 2;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.SteelBlue;
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(160, 220);
            btnGiris.Margin = new Padding(3, 4, 3, 4);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(251, 51);
            btnGiris.TabIndex = 1;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // GirisForm
            // 
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 388);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtSicilNo);
            Controls.Add(lblSicilNo);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GirisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Doktor Girişi";
            Load += btnGiris_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblSicilNo;
        private System.Windows.Forms.TextBox txtSicilNo;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnGiris;
    }
}