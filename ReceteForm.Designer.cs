namespace EReceteSistemi
{
    partial class ReceteForm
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
            grpRecete = new GroupBox();
            btnReceteKaydet = new Button();
            lblMaxDoz = new Label();
            lstReceteIlaclari = new ListBox();
            label4 = new Label();
            btnIlacEkle = new Button();
            txtDoz = new TextBox();
            label3 = new Label();
            btnYeniRecete = new Button();
            cmbDoktor = new ComboBox();
            label2 = new Label();
            cmbHasta = new ComboBox();
            label1 = new Label();
            label5 = new Label();
            txtReceteler = new TextBox();
            cmbIlac = new ComboBox();
            label6 = new Label();
            grpRecete.SuspendLayout();
            SuspendLayout();
            // 
            // grpRecete
            // 
            grpRecete.Controls.Add(label6);
            grpRecete.Controls.Add(cmbIlac);
            grpRecete.Controls.Add(btnReceteKaydet);
            grpRecete.Controls.Add(lblMaxDoz);
            grpRecete.Controls.Add(lstReceteIlaclari);
            grpRecete.Controls.Add(label4);
            grpRecete.Controls.Add(btnIlacEkle);
            grpRecete.Controls.Add(txtDoz);
            grpRecete.Controls.Add(label3);
            grpRecete.Controls.Add(btnYeniRecete);
            grpRecete.Controls.Add(cmbDoktor);
            grpRecete.Controls.Add(label2);
            grpRecete.Controls.Add(cmbHasta);
            grpRecete.Controls.Add(label1);
            grpRecete.Location = new Point(12, 12);
            grpRecete.Name = "grpRecete";
            grpRecete.Size = new Size(420, 560);
            grpRecete.TabIndex = 0;
            grpRecete.TabStop = false;
            grpRecete.Text = "Reçete Yaz";
            // 
            // btnReceteKaydet
            // 
            btnReceteKaydet.BackColor = Color.SteelBlue;
            btnReceteKaydet.ForeColor = Color.White;
            btnReceteKaydet.Location = new Point(15, 503);
            btnReceteKaydet.Name = "btnReceteKaydet";
            btnReceteKaydet.Size = new Size(385, 40);
            btnReceteKaydet.TabIndex = 11;
            btnReceteKaydet.Text = "Reçeteyi Kaydet";
            btnReceteKaydet.UseVisualStyleBackColor = false;
            btnReceteKaydet.Click += btnReceteKaydet_Click;
            // 
            // lblMaxDoz
            // 
            lblMaxDoz.AutoSize = true;
            lblMaxDoz.ForeColor = Color.DimGray;
            lblMaxDoz.Location = new Point(261, 197);
            lblMaxDoz.Name = "lblMaxDoz";
            lblMaxDoz.Size = new Size(43, 20);
            lblMaxDoz.TabIndex = 7;
            lblMaxDoz.Text = "maks";
            // 
            // lstReceteIlaclari
            // 
            lstReceteIlaclari.FormattingEnabled = true;
            lstReceteIlaclari.Location = new Point(15, 305);
            lstReceteIlaclari.Name = "lstReceteIlaclari";
            lstReceteIlaclari.Size = new Size(385, 184);
            lstReceteIlaclari.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 280);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 9;
            label4.Text = "Reçetedeki İlaçlar:";
            // 
            // btnIlacEkle
            // 
            btnIlacEkle.Location = new Point(120, 230);
            btnIlacEkle.Name = "btnIlacEkle";
            btnIlacEkle.Size = new Size(280, 32);
            btnIlacEkle.TabIndex = 8;
            btnIlacEkle.Text = "İlacı Reçeteye Ekle";
            btnIlacEkle.UseVisualStyleBackColor = true;
            btnIlacEkle.Click += btnIlacEkle_Click;
            // 
            // txtDoz
            // 
            txtDoz.Location = new Point(145, 190);
            txtDoz.Name = "txtDoz";
            txtDoz.Size = new Size(110, 27);
            txtDoz.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 197);
            label3.Name = "label3";
            label3.Size = new Size(124, 20);
            label3.TabIndex = 5;
            label3.Text = "Günlük Doz (mg):";
            // 
            // btnYeniRecete
            // 
            btnYeniRecete.BackColor = Color.SeaGreen;
            btnYeniRecete.ForeColor = Color.White;
            btnYeniRecete.Location = new Point(120, 105);
            btnYeniRecete.Name = "btnYeniRecete";
            btnYeniRecete.Size = new Size(280, 32);
            btnYeniRecete.TabIndex = 4;
            btnYeniRecete.Text = "Yeni Reçete Başlat";
            btnYeniRecete.UseVisualStyleBackColor = false;
            btnYeniRecete.Click += btnYeniRecete_Click;
            // 
            // cmbDoktor
            // 
            cmbDoktor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDoktor.FormattingEnabled = true;
            cmbDoktor.Location = new Point(120, 69);
            cmbDoktor.Name = "cmbDoktor";
            cmbDoktor.Size = new Size(280, 28);
            cmbDoktor.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 72);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 2;
            label2.Text = "Doktor";
            // 
            // cmbHasta
            // 
            cmbHasta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHasta.FormattingEnabled = true;
            cmbHasta.Location = new Point(120, 32);
            cmbHasta.Name = "cmbHasta";
            cmbHasta.Size = new Size(280, 28);
            cmbHasta.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 35);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 0;
            label1.Text = "Hasta";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(450, 12);
            label5.Name = "label5";
            label5.Size = new Size(116, 20);
            label5.TabIndex = 1;
            label5.Text = "Kayıtlı Reçeteler";
            // 
            // txtReceteler
            // 
            txtReceteler.BackColor = Color.White;
            txtReceteler.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtReceteler.Location = new Point(450, 40);
            txtReceteler.Multiline = true;
            txtReceteler.Name = "txtReceteler";
            txtReceteler.ReadOnly = true;
            txtReceteler.ScrollBars = ScrollBars.Vertical;
            txtReceteler.Size = new Size(435, 532);
            txtReceteler.TabIndex = 2;
            // 
            // cmbIlac
            // 
            cmbIlac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIlac.FormattingEnabled = true;
            cmbIlac.Location = new Point(120, 157);
            cmbIlac.Name = "cmbIlac";
            cmbIlac.Size = new Size(280, 28);
            cmbIlac.TabIndex = 12;
            cmbIlac.SelectedIndexChanged += cmbIlac_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 165);
            label6.Name = "label6";
            label6.Size = new Size(35, 20);
            label6.TabIndex = 13;
            label6.Text = "İlaç:";
            // 
            // ReceteForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 583);
            Controls.Add(txtReceteler);
            Controls.Add(label5);
            Controls.Add(grpRecete);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ReceteForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Elektronik Reçete";
            Load += ReceteForm_Load;
            grpRecete.ResumeLayout(false);
            grpRecete.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpRecete;
        private Label label1;
        private Label label3;
        private Button btnYeniRecete;
        private ComboBox cmbDoktor;
        private Label label2;
        private ComboBox cmbHasta;
        private TextBox txtDoz;
        private Label lblMaxDoz;
        private ListBox lstReceteIlaclari;
        private Label label4;
        private Button btnIlacEkle;
        private Button btnReceteKaydet;
        private Label label5;
        private TextBox txtReceteler;
        private Label label6;
        private ComboBox cmbIlac;
    }
}