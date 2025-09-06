namespace LokantaMuhasebe.Forms
{
    partial class GunSonuForm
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
            dtGunSonuTarih = new DateTimePicker();
            btnHesapla = new Button();
            dgvGunSonu = new DataGridView();
            btnAnaMenu = new Button();
            lblGelir = new Label();
            lblCokSatan = new Label();
            lblAktifSiparis = new Label();
            btnUrunBazRapor = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGunSonu).BeginInit();
            SuspendLayout();
            // 
            // dtGunSonuTarih
            // 
            dtGunSonuTarih.Location = new Point(503, 164);
            dtGunSonuTarih.Name = "dtGunSonuTarih";
            dtGunSonuTarih.Size = new Size(200, 23);
            dtGunSonuTarih.TabIndex = 0;
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(459, 209);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(119, 23);
            btnHesapla.TabIndex = 1;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = true;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // dgvGunSonu
            // 
            dgvGunSonu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGunSonu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGunSonu.Location = new Point(12, 2);
            dgvGunSonu.Name = "dgvGunSonu";
            dgvGunSonu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGunSonu.Size = new Size(441, 436);
            dgvGunSonu.TabIndex = 7;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(523, 238);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(119, 23);
            btnAnaMenu.TabIndex = 8;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // lblGelir
            // 
            lblGelir.AutoSize = true;
            lblGelir.ForeColor = Color.FromArgb(0, 192, 0);
            lblGelir.Location = new Point(500, 275);
            lblGelir.Name = "lblGelir";
            lblGelir.Size = new Size(31, 15);
            lblGelir.TabIndex = 9;
            lblGelir.Text = "Gelir";
            // 
            // lblCokSatan
            // 
            lblCokSatan.AutoSize = true;
            lblCokSatan.ForeColor = Color.FromArgb(0, 192, 0);
            lblCokSatan.Location = new Point(500, 325);
            lblCokSatan.Name = "lblCokSatan";
            lblCokSatan.Size = new Size(60, 15);
            lblCokSatan.TabIndex = 12;
            lblCokSatan.Text = "Çok Satan";
            // 
            // lblAktifSiparis
            // 
            lblAktifSiparis.AutoSize = true;
            lblAktifSiparis.ForeColor = Color.FromArgb(0, 192, 0);
            lblAktifSiparis.Location = new Point(500, 375);
            lblAktifSiparis.Name = "lblAktifSiparis";
            lblAktifSiparis.Size = new Size(69, 15);
            lblAktifSiparis.TabIndex = 13;
            lblAktifSiparis.Text = "Aktif Sipariş";
            // 
            // btnUrunBazRapor
            // 
            btnUrunBazRapor.Location = new Point(584, 209);
            btnUrunBazRapor.Name = "btnUrunBazRapor";
            btnUrunBazRapor.Size = new Size(119, 23);
            btnUrunBazRapor.TabIndex = 14;
            btnUrunBazRapor.Text = "Ürün Bazlı Rapor";
            btnUrunBazRapor.UseVisualStyleBackColor = true;
            btnUrunBazRapor.Click += btnUrunBazRapor_Click;
            // 
            // GunSonuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUrunBazRapor);
            Controls.Add(lblAktifSiparis);
            Controls.Add(lblCokSatan);
            Controls.Add(lblGelir);
            Controls.Add(btnAnaMenu);
            Controls.Add(dgvGunSonu);
            Controls.Add(btnHesapla);
            Controls.Add(dtGunSonuTarih);
            Name = "GunSonuForm";
            Text = "ad";
            Load += GunSonuForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGunSonu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtGunSonuTarih;
        private Button btnHesapla;
        private DataGridView dgvGunSonu;
        private Button btnAnaMenu;
        private Label lblGelir;
        private Label lblCokSatan;
        private Label lblAktifSiparis;
        private Button btnUrunBazRapor;
    }
}