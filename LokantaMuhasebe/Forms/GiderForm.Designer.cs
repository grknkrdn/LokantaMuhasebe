namespace LokantaMuhasebe.Forms
{
    partial class GiderForm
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
            txtBaslik = new TextBox();
            txtAciklama = new TextBox();
            nudTutar = new NumericUpDown();
            dtTarih = new DateTimePicker();
            cmbKategori = new ComboBox();
            btnEkle = new Button();
            btnSil = new Button();
            dgvGiderler = new DataGridView();
            btnGeri = new Button();
            btnGuncelle = new Button();
            btnKasayaEkle = new Button();
            dtBaslangic = new DateTimePicker();
            dtBitis = new DateTimePicker();
            btnFiltrele = new Button();
            ((System.ComponentModel.ISupportInitialize)nudTutar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGiderler).BeginInit();
            SuspendLayout();
            // 
            // txtBaslik
            // 
            txtBaslik.Location = new Point(54, 266);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.PlaceholderText = "Başlık";
            txtBaslik.Size = new Size(100, 23);
            txtBaslik.TabIndex = 0;
            txtBaslik.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(54, 295);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.PlaceholderText = "Açıklama";
            txtAciklama.Size = new Size(100, 23);
            txtAciklama.TabIndex = 1;
            txtAciklama.TextAlign = HorizontalAlignment.Center;
            // 
            // nudTutar
            // 
            nudTutar.Location = new Point(169, 296);
            nudTutar.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTutar.Name = "nudTutar";
            nudTutar.Size = new Size(120, 23);
            nudTutar.TabIndex = 2;
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(76, 325);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(200, 23);
            dtTarih.TabIndex = 3;
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(169, 266);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(121, 23);
            cmbKategori.TabIndex = 4;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(121, 354);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 23);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Ekle ";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(333, 354);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 23);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil ";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // dgvGiderler
            // 
            dgvGiderler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiderler.Location = new Point(3, 30);
            dgvGiderler.Name = "dgvGiderler";
            dgvGiderler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiderler.Size = new Size(797, 230);
            dgvGiderler.TabIndex = 7;
            dgvGiderler.CellClick += dgvGiderler_CellClick;
            // 
            // btnGeri
            // 
            btnGeri.Location = new Point(347, 415);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(120, 23);
            btnGeri.TabIndex = 8;
            btnGeri.Text = "Ana menüye dön";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(227, 354);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(100, 23);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnKasayaEkle
            // 
            btnKasayaEkle.Location = new Point(439, 354);
            btnKasayaEkle.Name = "btnKasayaEkle";
            btnKasayaEkle.Size = new Size(100, 23);
            btnKasayaEkle.TabIndex = 10;
            btnKasayaEkle.Text = "Kasaya Ekle";
            btnKasayaEkle.UseVisualStyleBackColor = true;
            btnKasayaEkle.Click += btnKasayaEkle_Click;
            // 
            // dtBaslangic
            // 
            dtBaslangic.Location = new Point(121, 1);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new Size(200, 23);
            dtBaslangic.TabIndex = 11;
            // 
            // dtBitis
            // 
            dtBitis.Location = new Point(327, 1);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new Size(200, 23);
            dtBitis.TabIndex = 12;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(533, 3);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(75, 23);
            btnFiltrele.TabIndex = 13;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // GiderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnFiltrele);
            Controls.Add(dtBitis);
            Controls.Add(dtBaslangic);
            Controls.Add(btnKasayaEkle);
            Controls.Add(btnGuncelle);
            Controls.Add(btnGeri);
            Controls.Add(dgvGiderler);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(cmbKategori);
            Controls.Add(dtTarih);
            Controls.Add(nudTutar);
            Controls.Add(txtAciklama);
            Controls.Add(txtBaslik);
            Name = "GiderForm";
            Text = "GiderForm";
            ((System.ComponentModel.ISupportInitialize)nudTutar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGiderler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBaslik;
        private TextBox txtAciklama;
        private NumericUpDown nudTutar;
        private DateTimePicker dtTarih;
        private ComboBox cmbKategori;
        private Button btnEkle;
        private Button btnSil;
        private DataGridView dgvGiderler;
        private Button btnGeri;
        private Button btnGuncelle;
        private Button btnKasayaEkle;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private Button btnFiltrele;
    }
}