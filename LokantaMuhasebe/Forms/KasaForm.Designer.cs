namespace LokantaMuhasebe.Forms
{
    partial class KasaForm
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
            dgvKasa = new DataGridView();
            dtBaslangic = new DateTimePicker();
            dtBitis = new DateTimePicker();
            cmbTur = new ComboBox();
            btnFiltrele = new Button();
            txtAciklama = new TextBox();
            nudTutar = new NumericUpDown();
            cmbEkleTur = new ComboBox();
            btnEkle = new Button();
            btnAnaMenu = new Button();
            btnSil = new Button();
            lblGelir = new Label();
            lblGider = new Label();
            lblNetBakiye = new Label();
            dtEkleTarih = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvKasa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTutar).BeginInit();
            SuspendLayout();
            // 
            // dgvKasa
            // 
            dgvKasa.AccessibleDescription = "Hareket listesi";
            dgvKasa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKasa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKasa.Location = new Point(2, 127);
            dgvKasa.Name = "dgvKasa";
            dgvKasa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKasa.Size = new Size(794, 204);
            dgvKasa.TabIndex = 0;
            dgvKasa.CellClick += dgvKasa_CellClick;
            // 
            // dtBaslangic
            // 
            dtBaslangic.AccessibleDescription = "Başlangıç tarihi";
            dtBaslangic.Location = new Point(153, 64);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new Size(200, 23);
            dtBaslangic.TabIndex = 1;
            // 
            // dtBitis
            // 
            dtBitis.AccessibleDescription = "Bitiş tarihi";
            dtBitis.Location = new Point(359, 64);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new Size(200, 23);
            dtBitis.TabIndex = 2;
            // 
            // cmbTur
            // 
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.FormattingEnabled = true;
            cmbTur.Location = new Point(359, 17);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(109, 23);
            cmbTur.TabIndex = 5;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(570, 64);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(109, 23);
            btnFiltrele.TabIndex = 7;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(125, 337);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.PlaceholderText = "Açıklama";
            txtAciklama.Size = new Size(100, 23);
            txtAciklama.TabIndex = 10;
            // 
            // nudTutar
            // 
            nudTutar.Location = new Point(231, 337);
            nudTutar.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudTutar.Name = "nudTutar";
            nudTutar.Size = new Size(100, 23);
            nudTutar.TabIndex = 11;
            // 
            // cmbEkleTur
            // 
            cmbEkleTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEkleTur.FormattingEnabled = true;
            cmbEkleTur.Location = new Point(125, 367);
            cmbEkleTur.Name = "cmbEkleTur";
            cmbEkleTur.Size = new Size(100, 23);
            cmbEkleTur.TabIndex = 12;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(231, 366);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 23);
            btnEkle.TabIndex = 13;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(231, 396);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(100, 23);
            btnAnaMenu.TabIndex = 14;
            btnAnaMenu.Text = "Ana Menü";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(125, 396);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 23);
            btnSil.TabIndex = 15;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // lblGelir
            // 
            lblGelir.AutoSize = true;
            lblGelir.ForeColor = Color.FromArgb(0, 192, 0);
            lblGelir.Location = new Point(588, 345);
            lblGelir.Name = "lblGelir";
            lblGelir.Size = new Size(95, 15);
            lblGelir.TabIndex = 16;
            lblGelir.Text = "Toplam Gelir: 0 ₺";
            // 
            // lblGider
            // 
            lblGider.AutoSize = true;
            lblGider.ForeColor = Color.FromArgb(0, 192, 0);
            lblGider.Location = new Point(588, 384);
            lblGider.Name = "lblGider";
            lblGider.Size = new Size(99, 15);
            lblGider.TabIndex = 17;
            lblGider.Text = "Toplam Gider: 0 ₺";
            // 
            // lblNetBakiye
            // 
            lblNetBakiye.AutoSize = true;
            lblNetBakiye.ForeColor = Color.FromArgb(0, 192, 0);
            lblNetBakiye.Location = new Point(588, 426);
            lblNetBakiye.Name = "lblNetBakiye";
            lblNetBakiye.Size = new Size(84, 15);
            lblNetBakiye.TabIndex = 18;
            lblNetBakiye.Text = "Net Bakiye: 0 ₺";
            // 
            // dtEkleTarih
            // 
            dtEkleTarih.Location = new Point(337, 333);
            dtEkleTarih.Name = "dtEkleTarih";
            dtEkleTarih.Size = new Size(160, 23);
            dtEkleTarih.TabIndex = 19;
            // 
            // KasaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtEkleTarih);
            Controls.Add(lblNetBakiye);
            Controls.Add(lblGider);
            Controls.Add(lblGelir);
            Controls.Add(btnSil);
            Controls.Add(btnAnaMenu);
            Controls.Add(btnEkle);
            Controls.Add(cmbEkleTur);
            Controls.Add(nudTutar);
            Controls.Add(txtAciklama);
            Controls.Add(btnFiltrele);
            Controls.Add(cmbTur);
            Controls.Add(dtBitis);
            Controls.Add(dtBaslangic);
            Controls.Add(dgvKasa);
            Name = "KasaForm";
            Text = "KasaForm";
            Load += KasaForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKasa).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTutar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvKasa;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private ComboBox cmbTur;
        private Button btnFiltrele;
        private TextBox txtAciklama;
        private NumericUpDown nudTutar;
        private ComboBox cmbEkleTur;
        private Button btnEkle;
        private Button btnAnaMenu;
        private Button btnSil;
        private Label lblGelir;
        private Label lblGider;
        private Label lblNetBakiye;
        private DateTimePicker dtEkleTarih;
    }
}