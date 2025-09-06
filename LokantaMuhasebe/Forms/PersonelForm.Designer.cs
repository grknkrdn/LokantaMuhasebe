namespace LokantaMuhasebe.Forms
{
    partial class PersonelForm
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
            dgvPersoneller = new DataGridView();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            nudMaas = new NumericUpDown();
            btnEkle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnMaasOde = new Button();
            txtAciklama = new TextBox();
            btnAnaMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPersoneller).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaas).BeginInit();
            SuspendLayout();
            // 
            // dgvPersoneller
            // 
            dgvPersoneller.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersoneller.Location = new Point(4, 2);
            dgvPersoneller.Name = "dgvPersoneller";
            dgvPersoneller.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersoneller.Size = new Size(793, 226);
            dgvPersoneller.TabIndex = 0;
            dgvPersoneller.CellClick += dgvPersoneller_CellClick;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(123, 271);
            txtAd.Name = "txtAd";
            txtAd.PlaceholderText = "Ad";
            txtAd.Size = new Size(100, 23);
            txtAd.TabIndex = 1;
            txtAd.TextAlign = HorizontalAlignment.Center;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(229, 271);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.PlaceholderText = "Soyad";
            txtSoyad.Size = new Size(100, 23);
            txtSoyad.TabIndex = 2;
            txtSoyad.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(441, 270);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.PlaceholderText = "Telefon No";
            txtTelefon.Size = new Size(100, 23);
            txtTelefon.TabIndex = 3;
            txtTelefon.TextAlign = HorizontalAlignment.Center;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(547, 271);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "E-Mail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 4;
            txtEmail.TextAlign = HorizontalAlignment.Center;
            // 
            // nudMaas
            // 
            nudMaas.Location = new Point(653, 271);
            nudMaas.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudMaas.Name = "nudMaas";
            nudMaas.Size = new Size(120, 23);
            nudMaas.TabIndex = 5;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(170, 341);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 23);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(276, 370);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 23);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(276, 341);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(100, 23);
            btnGuncelle.TabIndex = 8;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnMaasOde
            // 
            btnMaasOde.Location = new Point(170, 370);
            btnMaasOde.Name = "btnMaasOde";
            btnMaasOde.Size = new Size(100, 23);
            btnMaasOde.TabIndex = 9;
            btnMaasOde.Text = "Maaş Öde";
            btnMaasOde.UseVisualStyleBackColor = true;
            btnMaasOde.Click += btnMaasOde_Click;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(335, 271);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.PlaceholderText = "Açıklama";
            txtAciklama.Size = new Size(100, 23);
            txtAciklama.TabIndex = 10;
            txtAciklama.TextAlign = HorizontalAlignment.Center;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(218, 399);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(111, 23);
            btnAnaMenu.TabIndex = 11;
            btnAnaMenu.Text = "Ana Menüye Dön";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // PersonelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnaMenu);
            Controls.Add(txtAciklama);
            Controls.Add(btnMaasOde);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(nudMaas);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefon);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(dgvPersoneller);
            Name = "PersonelForm";
            Text = "PersonelForm";
            ((System.ComponentModel.ISupportInitialize)dgvPersoneller).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPersoneller;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTelefon;
        private TextBox txtEmail;
        private NumericUpDown nudMaas;
        private Button btnEkle;
        private Button btnSil;
        private Button btnGuncelle;
        private Button btnMaasOde;
        private TextBox txtAciklama;
        private Button btnAnaMenu;
    }
}