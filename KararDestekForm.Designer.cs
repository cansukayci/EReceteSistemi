namespace EReceteSistemi
{
    partial class KararDestekForm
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
            label1 = new Label();
            cmbHasta = new ComboBox();
            btnRaporOlustur = new Button();
            txtRapor = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "Hasta:";
            // 
            // cmbHasta
            // 
            cmbHasta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHasta.FormattingEnabled = true;
            cmbHasta.Location = new Point(70, 15);
            cmbHasta.Name = "cmbHasta";
            cmbHasta.Size = new Size(300, 28);
            cmbHasta.TabIndex = 1;
            // 
            // btnRaporOlustur
            // 
            btnRaporOlustur.BackColor = Color.Firebrick;
            btnRaporOlustur.ForeColor = Color.White;
            btnRaporOlustur.Location = new Point(385, 11);
            btnRaporOlustur.Name = "btnRaporOlustur";
            btnRaporOlustur.Size = new Size(190, 32);
            btnRaporOlustur.TabIndex = 2;
            btnRaporOlustur.Text = "Rapor Oluştur";
            btnRaporOlustur.UseVisualStyleBackColor = false;
            btnRaporOlustur.Click += btnRaporOlustur_Click;
            // 
            // txtRapor
            // 
            txtRapor.BackColor = Color.White;
            txtRapor.Font = new Font("Consolas", 10F);
            txtRapor.Location = new Point(12, 55);
            txtRapor.Multiline = true;
            txtRapor.Name = "txtRapor";
            txtRapor.ReadOnly = true;
            txtRapor.ScrollBars = ScrollBars.Vertical;
            txtRapor.Size = new Size(735, 490);
            txtRapor.TabIndex = 3;
            // 
            // KararDestekForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(762, 553);
            Controls.Add(txtRapor);
            Controls.Add(btnRaporOlustur);
            Controls.Add(cmbHasta);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "KararDestekForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Klinik Karar Destek";
            Load += KararDestekForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbHasta;
        private Button btnRaporOlustur;
        private TextBox txtRapor;
    }
}