namespace LokantaMuhasebe.Forms
{
    partial class MasaForm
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
            txtMasaAdi = new TextBox();
            nudKapasite = new NumericUpDown();
            chkDurum = new CheckBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnGeri = new Button();
            dgvMasalar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudKapasite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMasalar).BeginInit();
            SuspendLayout();
            // 
            // txtMasaAdi
            // 
            txtMasaAdi.Location = new Point(424, 224);
            txtMasaAdi.MaximumSize = new Size(200, 50);
            txtMasaAdi.Name = "txtMasaAdi";
            txtMasaAdi.PlaceholderText = "Masa Adı";
            txtMasaAdi.Size = new Size(150, 23);
            txtMasaAdi.TabIndex = 1;
            // 
            // nudKapasite
            // 
            nudKapasite.Location = new Point(614, 224);
            nudKapasite.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudKapasite.MaximumSize = new Size(50, 0);
            nudKapasite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKapasite.MinimumSize = new Size(25, 0);
            nudKapasite.Name = "nudKapasite";
            nudKapasite.Size = new Size(50, 23);
            nudKapasite.TabIndex = 2;
            nudKapasite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkDurum
            // 
            chkDurum.AutoSize = true;
            chkDurum.Location = new Point(424, 253);
            chkDurum.Name = "chkDurum";
            chkDurum.Size = new Size(76, 19);
            chkDurum.TabIndex = 3;
            chkDurum.Text = "Aktif Mi ?";
            chkDurum.UseVisualStyleBackColor = true;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(424, 294);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 23);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(505, 294);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 23);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(586, 294);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGeri
            // 
            btnGeri.Location = new Point(424, 323);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(237, 23);
            btnGeri.TabIndex = 7;
            btnGeri.Text = "<< Ana Menüye Dön";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += btnGeri_Click;
            // 
            // dgvMasalar
            // 
            dgvMasalar.AllowUserToAddRows = false;
            dgvMasalar.AllowUserToDeleteRows = false;
            dgvMasalar.AllowUserToResizeRows = false;
            dgvMasalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMasalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMasalar.Location = new Point(2, 1);
            dgvMasalar.Name = "dgvMasalar";
            dgvMasalar.ReadOnly = true;
            dgvMasalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMasalar.Size = new Size(794, 195);
            dgvMasalar.TabIndex = 8;
            dgvMasalar.CellClick += dgvMasalar_CellClick;
            // 
            // MasaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvMasalar);
            Controls.Add(btnGeri);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(chkDurum);
            Controls.Add(nudKapasite);
            Controls.Add(txtMasaAdi);
            Name = "MasaForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudKapasite).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMasalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtMasaAdi;
        private CheckBox chkDurum;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        public NumericUpDown nudKapasite;
        private Button btnGeri;
        private DataGridView dgvMasalar;
    }
}