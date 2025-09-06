namespace LokantaMuhasebe.Forms
{
    partial class AnaForm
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
            components = new System.ComponentModel.Container();
            btnMasa = new Button();
            btnSiparis = new Button();
            btnUrun = new Button();
            btnKasa = new Button();
            btnGunSonu = new Button();
            btnCikis = new Button();
            lblKullanici = new Label();
            lblSaat = new Label();
            timerSaat = new System.Windows.Forms.Timer(components);
            btnKullanici = new Button();
            btnYedekleme = new Button();
            btnGiderler = new Button();
            btnPersonel = new Button();
            btnGelirler = new Button();
            btnGrafik = new Button();
            lblTarih = new Label();
            SuspendLayout();
            // 
            // btnMasa
            // 
            btnMasa.Location = new Point(321, 167);
            btnMasa.Name = "btnMasa";
            btnMasa.Size = new Size(141, 23);
            btnMasa.TabIndex = 0;
            btnMasa.Text = "Masa Yönetimi";
            btnMasa.UseVisualStyleBackColor = true;
            btnMasa.Click += btnMasa_Click;
            // 
            // btnSiparis
            // 
            btnSiparis.Location = new Point(468, 167);
            btnSiparis.Name = "btnSiparis";
            btnSiparis.Size = new Size(141, 23);
            btnSiparis.TabIndex = 1;
            btnSiparis.Text = "Sipariş Yönetimi";
            btnSiparis.UseVisualStyleBackColor = true;
            btnSiparis.Click += btnSiparis_Click;
            // 
            // btnUrun
            // 
            btnUrun.Location = new Point(615, 167);
            btnUrun.Name = "btnUrun";
            btnUrun.Size = new Size(141, 23);
            btnUrun.TabIndex = 2;
            btnUrun.Text = "Ürün Yönetimi";
            btnUrun.UseVisualStyleBackColor = true;
            btnUrun.Click += btnUrun_Click;
            // 
            // btnKasa
            // 
            btnKasa.Location = new Point(321, 196);
            btnKasa.Name = "btnKasa";
            btnKasa.Size = new Size(141, 23);
            btnKasa.TabIndex = 3;
            btnKasa.Text = "Kasa";
            btnKasa.UseVisualStyleBackColor = true;
            btnKasa.Click += btnKasa_Click;
            // 
            // btnGunSonu
            // 
            btnGunSonu.Location = new Point(468, 196);
            btnGunSonu.Name = "btnGunSonu";
            btnGunSonu.Size = new Size(141, 23);
            btnGunSonu.TabIndex = 4;
            btnGunSonu.Text = "Gün Sonu Raporu";
            btnGunSonu.UseVisualStyleBackColor = true;
            btnGunSonu.Click += btnGunSonu_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(615, 254);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(141, 23);
            btnCikis.TabIndex = 5;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // lblKullanici
            // 
            lblKullanici.AutoSize = true;
            lblKullanici.Font = new Font("Segoe UI", 15F);
            lblKullanici.ForeColor = Color.DarkBlue;
            lblKullanici.Location = new Point(400, 105);
            lblKullanici.Name = "lblKullanici";
            lblKullanici.Size = new Size(94, 28);
            lblKullanici.TabIndex = 6;
            lblKullanici.Text = "Kullanıcı :";
            // 
            // lblSaat
            // 
            lblSaat.AutoSize = true;
            lblSaat.Font = new Font("Segoe UI", 15F);
            lblSaat.ForeColor = Color.DarkBlue;
            lblSaat.Location = new Point(400, 70);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(59, 28);
            lblSaat.TabIndex = 7;
            lblSaat.Text = "Saat :";
            // 
            // timerSaat
            // 
            timerSaat.Enabled = true;
            timerSaat.Interval = 1000;
            timerSaat.Tick += timerSaat_Tick;
            // 
            // btnKullanici
            // 
            btnKullanici.Location = new Point(468, 225);
            btnKullanici.Name = "btnKullanici";
            btnKullanici.Size = new Size(139, 23);
            btnKullanici.TabIndex = 8;
            btnKullanici.Text = "Kullanıcı Yönetimi";
            btnKullanici.UseVisualStyleBackColor = true;
            btnKullanici.Click += btnKullanici_Click;
            // 
            // btnYedekleme
            // 
            btnYedekleme.Location = new Point(466, 254);
            btnYedekleme.Name = "btnYedekleme";
            btnYedekleme.Size = new Size(141, 23);
            btnYedekleme.TabIndex = 9;
            btnYedekleme.Text = "Veritabanı Yedekle";
            btnYedekleme.UseVisualStyleBackColor = true;
            btnYedekleme.Click += btnYedekleme_Click;
            // 
            // btnGiderler
            // 
            btnGiderler.Location = new Point(323, 225);
            btnGiderler.Name = "btnGiderler";
            btnGiderler.Size = new Size(141, 23);
            btnGiderler.TabIndex = 10;
            btnGiderler.Text = "Gider Yönetimi";
            btnGiderler.UseVisualStyleBackColor = true;
            btnGiderler.Click += btnGiderler_Click;
            // 
            // btnPersonel
            // 
            btnPersonel.Location = new Point(617, 225);
            btnPersonel.Name = "btnPersonel";
            btnPersonel.Size = new Size(139, 23);
            btnPersonel.TabIndex = 11;
            btnPersonel.Text = "Personel Yönetimi";
            btnPersonel.UseVisualStyleBackColor = true;
            btnPersonel.Click += btnPersonel_Click;
            // 
            // btnGelirler
            // 
            btnGelirler.Location = new Point(615, 196);
            btnGelirler.Name = "btnGelirler";
            btnGelirler.Size = new Size(141, 23);
            btnGelirler.TabIndex = 12;
            btnGelirler.Text = "Gelir Yönetimi";
            btnGelirler.UseVisualStyleBackColor = true;
            btnGelirler.Click += btnGelirler_Click;
            // 
            // btnGrafik
            // 
            btnGrafik.Location = new Point(321, 254);
            btnGrafik.Name = "btnGrafik";
            btnGrafik.Size = new Size(139, 23);
            btnGrafik.TabIndex = 13;
            btnGrafik.Text = "Grafik Menüsü";
            btnGrafik.UseVisualStyleBackColor = true;
            btnGrafik.Click += btnGrafik_Click;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Font = new Font("Segoe UI", 15F);
            lblTarih.ForeColor = Color.DarkBlue;
            lblTarih.Location = new Point(400, 35);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(53, 28);
            lblTarih.TabIndex = 14;
            lblTarih.Text = "Tarih";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTarih);
            Controls.Add(btnGrafik);
            Controls.Add(btnGelirler);
            Controls.Add(btnPersonel);
            Controls.Add(btnGiderler);
            Controls.Add(btnYedekleme);
            Controls.Add(btnKullanici);
            Controls.Add(lblSaat);
            Controls.Add(lblKullanici);
            Controls.Add(btnCikis);
            Controls.Add(btnGunSonu);
            Controls.Add(btnKasa);
            Controls.Add(btnUrun);
            Controls.Add(btnSiparis);
            Controls.Add(btnMasa);
            Name = "AnaForm";
            Text = "AnaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMasa;
        private Button btnSiparis;
        private Button btnUrun;
        private Button btnKasa;
        private Button btnGunSonu;
        private Button btnCikis;
        private Label lblKullanici;
        private Label lblSaat;
        private System.Windows.Forms.Timer timerSaat;
        private Button btnKullanici;
        private Button btnYedekleme;
        private Button btnGiderler;
        private Button btnPersonel;
        private Button btnGelirler;
        private Button btnGrafik;
        private Label lblTarih;
    }
}