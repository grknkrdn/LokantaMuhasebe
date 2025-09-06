namespace LokantaMuhasebe.Forms
{
    partial class SiparisForm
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
            cmbMasalar = new ComboBox();
            cbUrun = new ComboBox();
            nudAdet = new NumericUpDown();
            dgvSiparisler = new DataGridView();
            btnEkle = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnOdeme = new Button();
            btnAnaMenu = new Button();
            dgvDetaylar = new DataGridView();
            btnDetaySil = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetaylar).BeginInit();
            SuspendLayout();
            // 
            // cmbMasalar
            // 
            cmbMasalar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasalar.FormattingEnabled = true;
            cmbMasalar.Location = new Point(143, 168);
            cmbMasalar.Name = "cmbMasalar";
            cmbMasalar.Size = new Size(120, 23);
            cmbMasalar.TabIndex = 0;
            // 
            // cbUrun
            // 
            cbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUrun.FormattingEnabled = true;
            cbUrun.Location = new Point(271, 168);
            cbUrun.Name = "cbUrun";
            cbUrun.Size = new Size(120, 23);
            cbUrun.TabIndex = 1;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(397, 169);
            nudAdet.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(120, 23);
            nudAdet.TabIndex = 2;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgvSiparisler
            // 
            dgvSiparisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiparisler.Location = new Point(72, 273);
            dgvSiparisler.Name = "dgvSiparisler";
            dgvSiparisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparisler.Size = new Size(677, 150);
            dgvSiparisler.TabIndex = 3;
            dgvSiparisler.CellClick += dgvSiparisler_CellClick;
            dgvSiparisler.ColumnHeaderMouseClick += dgvSiparisler_ColumnHeaderMouseClick;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(144, 197);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(120, 30);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Sipariş Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(397, 198);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 30);
            btnKaydet.TabIndex = 5;
            btnKaydet.Text = "Siparişi Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(271, 233);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(120, 30);
            btnSil.TabIndex = 6;
            btnSil.Text = "Siparişi Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnOdeme
            // 
            btnOdeme.Location = new Point(397, 234);
            btnOdeme.Name = "btnOdeme";
            btnOdeme.Size = new Size(120, 29);
            btnOdeme.TabIndex = 7;
            btnOdeme.Text = "Ödeme Al";
            btnOdeme.UseVisualStyleBackColor = true;
            btnOdeme.Click += btnOdeme_Click;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(143, 233);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(120, 29);
            btnAnaMenu.TabIndex = 8;
            btnAnaMenu.Text = "Ana Menüye Dön";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // dgvDetaylar
            // 
            dgvDetaylar.AllowUserToAddRows = false;
            dgvDetaylar.AllowUserToDeleteRows = false;
            dgvDetaylar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetaylar.Location = new Point(72, 12);
            dgvDetaylar.MultiSelect = false;
            dgvDetaylar.Name = "dgvDetaylar";
            dgvDetaylar.ReadOnly = true;
            dgvDetaylar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetaylar.Size = new Size(677, 150);
            dgvDetaylar.TabIndex = 10;
            dgvDetaylar.CellClick += dgvDetaylar_CellClick;
            // 
            // btnDetaySil
            // 
            btnDetaySil.Location = new Point(271, 198);
            btnDetaySil.Name = "btnDetaySil";
            btnDetaySil.Size = new Size(120, 29);
            btnDetaySil.TabIndex = 11;
            btnDetaySil.Text = "Detay Sil";
            btnDetaySil.UseVisualStyleBackColor = true;
            btnDetaySil.Click += btnDetaySil_Click;
            // 
            // SiparisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDetaySil);
            Controls.Add(dgvDetaylar);
            Controls.Add(btnAnaMenu);
            Controls.Add(btnOdeme);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnEkle);
            Controls.Add(dgvSiparisler);
            Controls.Add(nudAdet);
            Controls.Add(cbUrun);
            Controls.Add(cmbMasalar);
            Name = "SiparisForm";
            Text = "SiparisForm";
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetaylar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbMasalar;
        private ComboBox cbUrun;
        private NumericUpDown nudAdet;
        private DataGridView dgvSiparisler;
        private Button btnEkle;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnOdeme;
        private Button btnAnaMenu;
        private DataGridView dgvDetaylar;
        private Button btnDetaySil;
    }
}