namespace EReceteSistemi
{
    partial class LabForm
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
            grpIstem = new GroupBox();
            btnTestIste = new Button();
            cmbTestTuru = new ComboBox();
            label2 = new Label();
            cmbHasta = new ComboBox();
            label1 = new Label();
            grpSonuc = new GroupBox();
            btnSonucKaydet = new Button();
            txtNot = new TextBox();
            label5 = new Label();
            txtSonuc = new TextBox();
            label4 = new Label();
            lblSeciliTest = new Label();
            btnTumTestler = new Button();
            btnKritikler = new Button();
            label6 = new Label();
            dgvTestler = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            btnTestSil = new Button();
            grpIstem.SuspendLayout();
            grpSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestler).BeginInit();
            SuspendLayout();
            // 
            // grpIstem
            // 
            grpIstem.Controls.Add(btnTestIste);
            grpIstem.Controls.Add(cmbTestTuru);
            grpIstem.Controls.Add(label2);
            grpIstem.Controls.Add(cmbHasta);
            grpIstem.Controls.Add(label1);
            grpIstem.Location = new Point(12, 12);
            grpIstem.Name = "grpIstem";
            grpIstem.Size = new Size(300, 165);
            grpIstem.TabIndex = 0;
            grpIstem.TabStop = false;
            grpIstem.Text = "Test İstemi";
            // 
            // btnTestIste
            // 
            btnTestIste.BackColor = Color.DarkOrange;
            btnTestIste.ForeColor = Color.White;
            btnTestIste.Location = new Point(95, 110);
            btnTestIste.Name = "btnTestIste";
            btnTestIste.Size = new Size(190, 35);
            btnTestIste.TabIndex = 4;
            btnTestIste.Text = "Test İste";
            btnTestIste.UseVisualStyleBackColor = false;
            btnTestIste.Click += btnTestIste_Click;
            // 
            // cmbTestTuru
            // 
            cmbTestTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTestTuru.FormattingEnabled = true;
            cmbTestTuru.Items.AddRange(new object[] { "Açlık Kan Şekeri", "Potasyum", "Hemoglobin" });
            cmbTestTuru.Location = new Point(95, 69);
            cmbTestTuru.Name = "cmbTestTuru";
            cmbTestTuru.Size = new Size(190, 28);
            cmbTestTuru.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 72);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 2;
            label2.Text = "Test Türü:";
            // 
            // cmbHasta
            // 
            cmbHasta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHasta.FormattingEnabled = true;
            cmbHasta.Location = new Point(95, 32);
            cmbHasta.Name = "cmbHasta";
            cmbHasta.Size = new Size(190, 28);
            cmbHasta.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 35);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 0;
            label1.Text = "Hasta:";
            // 
            // grpSonuc
            // 
            grpSonuc.Controls.Add(btnSonucKaydet);
            grpSonuc.Controls.Add(txtNot);
            grpSonuc.Controls.Add(label5);
            grpSonuc.Controls.Add(txtSonuc);
            grpSonuc.Controls.Add(label4);
            grpSonuc.Controls.Add(lblSeciliTest);
            grpSonuc.Location = new Point(12, 190);
            grpSonuc.Name = "grpSonuc";
            grpSonuc.Size = new Size(300, 215);
            grpSonuc.TabIndex = 1;
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Sonuç Girişi";
            // 
            // btnSonucKaydet
            // 
            btnSonucKaydet.BackColor = Color.SteelBlue;
            btnSonucKaydet.ForeColor = Color.White;
            btnSonucKaydet.Location = new Point(95, 160);
            btnSonucKaydet.Name = "btnSonucKaydet";
            btnSonucKaydet.Size = new Size(190, 35);
            btnSonucKaydet.TabIndex = 5;
            btnSonucKaydet.Text = "Sonucu Kaydet";
            btnSonucKaydet.UseVisualStyleBackColor = false;
            btnSonucKaydet.Click += btnSonucKaydet_Click;
            // 
            // txtNot
            // 
            txtNot.Location = new Point(95, 119);
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(190, 27);
            txtNot.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 122);
            label5.Name = "label5";
            label5.Size = new Size(37, 20);
            label5.TabIndex = 3;
            label5.Text = "Not:";
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(95, 82);
            txtSonuc.Name = "txtSonuc";
            txtSonuc.Size = new Size(190, 27);
            txtSonuc.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 85);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 1;
            label4.Text = "Sonuç:";
            // 
            // lblSeciliTest
            // 
            lblSeciliTest.ForeColor = Color.DimGray;
            lblSeciliTest.Location = new Point(15, 28);
            lblSeciliTest.Name = "lblSeciliTest";
            lblSeciliTest.Size = new Size(270, 42);
            lblSeciliTest.TabIndex = 0;
            lblSeciliTest.Text = "Sağdaki tablodan bir test seçin.";
            // 
            // btnTumTestler
            // 
            btnTumTestler.BackColor = Color.SeaGreen;
            btnTumTestler.ForeColor = Color.White;
            btnTumTestler.Location = new Point(12, 420);
            btnTumTestler.Name = "btnTumTestler";
            btnTumTestler.Size = new Size(145, 35);
            btnTumTestler.TabIndex = 2;
            btnTumTestler.Text = "Tüm Testler";
            btnTumTestler.UseVisualStyleBackColor = false;
            btnTumTestler.Click += btnTumTestler_Click;
            // 
            // btnKritikler
            // 
            btnKritikler.BackColor = Color.Firebrick;
            btnKritikler.ForeColor = Color.White;
            btnKritikler.Location = new Point(167, 420);
            btnKritikler.Name = "btnKritikler";
            btnKritikler.Size = new Size(145, 35);
            btnKritikler.TabIndex = 3;
            btnKritikler.Text = "Sadece Kritikler";
            btnKritikler.UseVisualStyleBackColor = false;
            btnKritikler.Click += btnKritikler_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 470);
            label6.Name = "label6";
            label6.Size = new Size(212, 20);
            label6.TabIndex = 4;
            label6.Text = "Kırmızı: Kritik, Sarı: Normal dışı";
            // 
            // dgvTestler
            // 
            dgvTestler.AllowUserToAddRows = false;
            dgvTestler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTestler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTestler.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            dgvTestler.Location = new Point(330, 12);
            dgvTestler.MultiSelect = false;
            dgvTestler.Name = "dgvTestler";
            dgvTestler.ReadOnly = true;
            dgvTestler.RowHeadersVisible = false;
            dgvTestler.RowHeadersWidth = 51;
            dgvTestler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTestler.Size = new Size(605, 535);
            dgvTestler.TabIndex = 5;
            dgvTestler.SelectionChanged += dgvTestler_SelectionChanged;
            // 
            // Column1
            // 
            Column1.HeaderText = "No";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Hasta";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Test";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Sonuç";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Birim";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.HeaderText = "Normal Aralık";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.HeaderText = "Durum";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // btnTestSil
            // 
            btnTestSil.BackColor = Color.Gray;
            btnTestSil.ForeColor = Color.White;
            btnTestSil.Location = new Point(12, 515);
            btnTestSil.Name = "btnTestSil";
            btnTestSil.Size = new Size(300, 35);
            btnTestSil.TabIndex = 6;
            btnTestSil.Text = "Seçili Testi Sil";
            btnTestSil.UseVisualStyleBackColor = false;
            btnTestSil.Click += btnTestSil_Click;
            // 
            // LabForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(952, 553);
            Controls.Add(btnTestSil);
            Controls.Add(dgvTestler);
            Controls.Add(label6);
            Controls.Add(btnKritikler);
            Controls.Add(btnTumTestler);
            Controls.Add(grpSonuc);
            Controls.Add(grpIstem);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LabForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Laboratuvar";
            Load += LabForm_Load;
            grpIstem.ResumeLayout(false);
            grpIstem.PerformLayout();
            grpSonuc.ResumeLayout(false);
            grpSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTestler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpIstem;
        private ComboBox cmbHasta;
        private Label label1;
        private Button btnTestIste;
        private ComboBox cmbTestTuru;
        private Label label2;
        private GroupBox grpSonuc;
        private Label label5;
        private TextBox txtSonuc;
        private Label label4;
        private Label lblSeciliTest;
        private Button btnSonucKaydet;
        private TextBox txtNot;
        private Button btnTumTestler;
        private Button btnKritikler;
        private Label label6;
        private DataGridView dgvTestler;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private Button btnTestSil;
    }
}