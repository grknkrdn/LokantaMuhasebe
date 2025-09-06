namespace LokantaMuhasebe.Forms
{
    partial class KullaniciForm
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
            txtKullaniciAdi = new TextBox();
            txtAdSoyad = new TextBox();
            txtSifre = new TextBox();
            btnEkle = new Button();
            btnSil = new Button();
            toolTip1 = new ToolTip(components);
            cmbRol = new ComboBox();
            btnGuncelle = new Button();
            btnGeri = new Button();
            txtTelefon = new TextBox();
            dtKayit = new DateTimePicker();
            txtEmail = new TextBox();
            dgvKullanicilar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            SuspendLayout();
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(80, 274);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.PlaceholderText = "Kullanıcı Adı";
            txtKullaniciAdi.Size = new Size(114, 23);
            txtKullaniciAdi.TabIndex = 1;
            txtKullaniciAdi.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(320, 274);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.PlaceholderText = "Ad Soyad";
            txtAdSoyad.Size = new Size(114, 23);
            txtAdSoyad.TabIndex = 2;
            txtAdSoyad.TextAlign = HorizontalAlignment.Center;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(200, 274);
            txtSifre.Name = "txtSifre";
            txtSifre.PlaceholderText = "Şifre";
            txtSifre.Size = new Size(114, 23);
            txtSifre.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(320, 317);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(128, 23);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(320, 354);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(128, 23);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(440, 274);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(114, 23);
            cmbRol.TabIndex = 7;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(454, 317);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(128, 23);
            btnGuncelle.TabIndex = 8;
            btnGuncelle.Text = "Kullanıcıyı Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnGeri
            // 
            btnGeri.Location = new Point(454, 354);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(128, 23);
            btnGeri.TabIndex = 9;
            btnGeri.Text = "Ana menüye dön";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(80, 317);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "Telefon No";
            txtTelefon.Size = new Size(167, 23);
            txtTelefon.TabIndex = 10;
            // 
            // dtKayit
            // 
            dtKayit.Location = new Point(80, 386);
            dtKayit.Name = "dtKayit";
            dtKayit.Size = new Size(167, 23);
            dtKayit.TabIndex = 11;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(80, 355);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "E-Mail";
            txtEmail.Size = new Size(167, 23);
            txtEmail.TabIndex = 12;
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilar.Location = new Point(12, 12);
            dgvKullanicilar.MultiSelect = false;
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.Size = new Size(776, 234);
            dgvKullanicilar.TabIndex = 14;
            dgvKullanicilar.CellClick += dgvKullanicilar_CellClick;
            // 
            // KullaniciForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKullanicilar);
            Controls.Add(txtEmail);
            Controls.Add(dtKayit);
            Controls.Add(txtTelefon);
            Controls.Add(btnGeri);
            Controls.Add(btnGuncelle);
            Controls.Add(cmbRol);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(txtSifre);
            Controls.Add(txtAdSoyad);
            Controls.Add(txtKullaniciAdi);
            Name = "KullaniciForm";
            Text = "KullaniciForm";
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtKullaniciAdi;
        private TextBox txtAdSoyad;
        private TextBox txtSifre;
        private Button btnEkle;
        private Button btnSil;
        private ToolTip toolTip1;
        private ComboBox cmbRol;
        private Button btnGuncelle;
        private Button btnGeri;
        private TextBox txtTelefon;
        private DateTimePicker dtKayit;
        private TextBox txtEmail;
        private DataGridView dgvKullanicilar;
        

        }
    }