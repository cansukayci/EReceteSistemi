namespace EReceteSistemi
{
    partial class HastaForm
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
            grpYeniHasta = new GroupBox();
            txtAlerji = new TextBox();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTc = new TextBox();
            btnKaydet = new Button();
            txtYas = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            grpAra = new GroupBox();
            txtAraSoyad = new TextBox();
            label9 = new Label();
            btnAdSoyadAra = new Button();
            txtAraAd = new TextBox();
            label8 = new Label();
            btnTcAra = new Button();
            txtAraTc = new TextBox();
            label7 = new Label();
            label10 = new Label();
            label11 = new Label();
            dgvHastalar = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            dgvDoktorlar = new DataGridView();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            grpYeniHasta.SuspendLayout();
            grpAra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoktorlar).BeginInit();
            SuspendLayout();
            // 
            // grpYeniHasta
            // 
            grpYeniHasta.Controls.Add(txtAlerji);
            grpYeniHasta.Controls.Add(txtAd);
            grpYeniHasta.Controls.Add(txtSoyad);
            grpYeniHasta.Controls.Add(txtTc);
            grpYeniHasta.Controls.Add(btnKaydet);
            grpYeniHasta.Controls.Add(txtYas);
            grpYeniHasta.Controls.Add(label6);
            grpYeniHasta.Controls.Add(label5);
            grpYeniHasta.Controls.Add(label4);
            grpYeniHasta.Controls.Add(label3);
            grpYeniHasta.Controls.Add(label1);
            grpYeniHasta.Location = new Point(12, 12);
            grpYeniHasta.Name = "grpYeniHasta";
            grpYeniHasta.Size = new Size(300, 285);
            grpYeniHasta.TabIndex = 0;
            grpYeniHasta.TabStop = false;
            grpYeniHasta.Text = "Yeni Hast Kaydı";
            // 
            // txtAlerji
            // 
            txtAlerji.Location = new Point(105, 197);
            txtAlerji.Name = "txtAlerji";
            txtAlerji.Size = new Size(125, 27);
            txtAlerji.TabIndex = 11;
            txtAlerji.TextChanged += txtAlerji_TextChanged;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(105, 72);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(180, 27);
            txtAd.TabIndex = 10;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(105, 112);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(180, 27);
            txtSoyad.TabIndex = 8;
            // 
            // txtTc
            // 
            txtTc.Location = new Point(105, 32);
            txtTc.MaxLength = 11;
            txtTc.Name = "txtTc";
            txtTc.Size = new Size(180, 27);
            txtTc.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.SteelBlue;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(105, 244);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(180, 35);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtYas
            // 
            txtYas.Location = new Point(105, 152);
            txtYas.MaxLength = 3727;
            txtYas.Name = "txtYas";
            txtYas.Size = new Size(125, 27);
            txtYas.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 204);
            label6.Name = "label6";
            label6.Size = new Size(47, 20);
            label6.TabIndex = 5;
            label6.Text = "Alerji:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 159);
            label5.Name = "label5";
            label5.Size = new Size(33, 20);
            label5.TabIndex = 4;
            label5.Text = "Yaş:";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 119);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 3;
            label4.Text = "Soyad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 79);
            label3.Name = "label3";
            label3.Size = new Size(31, 20);
            label3.TabIndex = 2;
            label3.Text = "Ad:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 35);
            label1.Name = "label1";
            label1.Size = new Size(25, 20);
            label1.TabIndex = 0;
            label1.Text = "TC";
            // 
            // grpAra
            // 
            grpAra.Controls.Add(txtAraSoyad);
            grpAra.Controls.Add(label9);
            grpAra.Controls.Add(btnAdSoyadAra);
            grpAra.Controls.Add(txtAraAd);
            grpAra.Controls.Add(label8);
            grpAra.Controls.Add(btnTcAra);
            grpAra.Controls.Add(txtAraTc);
            grpAra.Controls.Add(label7);
            grpAra.Location = new Point(12, 310);
            grpAra.Name = "grpAra";
            grpAra.Size = new Size(300, 240);
            grpAra.TabIndex = 1;
            grpAra.TabStop = false;
            grpAra.Text = "Hasta Adı";
            grpAra.Enter += grpAra_Enter;
            // 
            // txtAraSoyad
            // 
            txtAraSoyad.Location = new Point(105, 147);
            txtAraSoyad.Name = "txtAraSoyad";
            txtAraSoyad.Size = new Size(180, 27);
            txtAraSoyad.TabIndex = 7;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 150);
            label9.Name = "label9";
            label9.Size = new Size(53, 20);
            label9.TabIndex = 6;
            label9.Text = "Soyad:";
            // 
            // btnAdSoyadAra
            // 
            btnAdSoyadAra.Location = new Point(105, 182);
            btnAdSoyadAra.Name = "btnAdSoyadAra";
            btnAdSoyadAra.Size = new Size(180, 30);
            btnAdSoyadAra.TabIndex = 5;
            btnAdSoyadAra.Text = "Ad Soyad ile Ara";
            btnAdSoyadAra.UseVisualStyleBackColor = true;
            btnAdSoyadAra.Click += btnAdSoyadAra_Click;
            // 
            // txtAraAd
            // 
            txtAraAd.Location = new Point(105, 112);
            txtAraAd.Name = "txtAraAd";
            txtAraAd.Size = new Size(180, 27);
            txtAraAd.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 115);
            label8.Name = "label8";
            label8.Size = new Size(31, 20);
            label8.TabIndex = 3;
            label8.Text = "Ad:";
            // 
            // btnTcAra
            // 
            btnTcAra.Location = new Point(105, 65);
            btnTcAra.Name = "btnTcAra";
            btnTcAra.Size = new Size(180, 30);
            btnTcAra.TabIndex = 2;
            btnTcAra.Text = "TC ile Ara";
            btnTcAra.UseVisualStyleBackColor = true;
            btnTcAra.Click += btnTcAra_Click;
            // 
            // txtAraTc
            // 
            txtAraTc.Location = new Point(105, 26);
            txtAraTc.MaxLength = 11;
            txtAraTc.Name = "txtAraTc";
            txtAraTc.Size = new Size(125, 27);
            txtAraTc.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 35);
            label7.Name = "label7";
            label7.Size = new Size(52, 20);
            label7.TabIndex = 0;
            label7.Text = "TC No:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(330, 12);
            label10.Name = "label10";
            label10.Size = new Size(109, 20);
            label10.TabIndex = 3;
            label10.Text = "Kayıtlı Hastalar";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(330, 355);
            label11.Name = "label11";
            label11.Size = new Size(72, 20);
            label11.TabIndex = 4;
            label11.Text = "Doktorlar";
            // 
            // dgvHastalar
            // 
            dgvHastalar.AllowUserToAddRows = false;
            dgvHastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHastalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHastalar.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvHastalar.Location = new Point(330, 40);
            dgvHastalar.Name = "dgvHastalar";
            dgvHastalar.ReadOnly = true;
            dgvHastalar.RowHeadersVisible = false;
            dgvHastalar.RowHeadersWidth = 51;
            dgvHastalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHastalar.Size = new Size(555, 300);
            dgvHastalar.TabIndex = 5;
            // 
            // Column1
            // 
            Column1.HeaderText = "TC No";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Ad Soyad";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Yaş";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Alerji";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // dgvDoktorlar
            // 
            dgvDoktorlar.AllowUserToAddRows = false;
            dgvDoktorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoktorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoktorlar.Columns.AddRange(new DataGridViewColumn[] { Column5, Column6, Column7, Column8 });
            dgvDoktorlar.Location = new Point(330, 383);
            dgvDoktorlar.Name = "dgvDoktorlar";
            dgvDoktorlar.ReadOnly = true;
            dgvDoktorlar.RowHeadersVisible = false;
            dgvDoktorlar.RowHeadersWidth = 51;
            dgvDoktorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoktorlar.Size = new Size(555, 167);
            dgvDoktorlar.TabIndex = 6;
            // 
            // Column5
            // 
            Column5.HeaderText = "Ad Soyad";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.HeaderText = "Branş";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.HeaderText = "Sicil";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            Column8.HeaderText = "No";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // HastaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 563);
            Controls.Add(dgvDoktorlar);
            Controls.Add(dgvHastalar);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(grpAra);
            Controls.Add(grpYeniHasta);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "HastaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hasta / Doktor İşlemleri";
            Load += HastaForm_Load;
            grpYeniHasta.ResumeLayout(false);
            grpYeniHasta.PerformLayout();
            grpAra.ResumeLayout(false);
            grpAra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoktorlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpYeniHasta;
        private GroupBox grpAra;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtSoyad;
        private TextBox txtTc;
        private TextBox txtYas;
        private TextBox txtAlerji;
        private Button btnKaydet;
        private Button btnTcAra;
        private TextBox txtAraTc;
        private Label label7;
        private Label label9;
        private Button btnAdSoyadAra;
        private TextBox txtAraAd;
        private Label label8;
        private TextBox txtAraSoyad;
        private Label label10;
        private Label label11;
        private DataGridView dgvHastalar;
        private DataGridView dgvDoktorlar;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private TextBox txtAd;
    }
}