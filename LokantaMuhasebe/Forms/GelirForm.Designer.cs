namespace LokantaMuhasebe.Forms
{
    partial class GelirForm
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
            dtBaslangic = new DateTimePicker();
            dtBitis = new DateTimePicker();
            dgvSiparisler = new DataGridView();
            btnFiltrele = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnManuelEkle = new Button();
            btnKapat = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).BeginInit();
            SuspendLayout();
            // 
            // dtBaslangic
            // 
            dtBaslangic.Location = new Point(180, 12);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new Size(200, 23);
            dtBaslangic.TabIndex = 0;
            // 
            // dtBitis
            // 
            dtBitis.Location = new Point(386, 12);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new Size(200, 23);
            dtBitis.TabIndex = 1;
            // 
            // dgvSiparisler
            // 
            dgvSiparisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiparisler.Location = new Point(6, 68);
            dgvSiparisler.Name = "dgvSiparisler";
            dgvSiparisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparisler.Size = new Size(782, 243);
            dgvSiparisler.TabIndex = 2;
            dgvSiparisler.ColumnHeaderMouseClick += dgvSiparisler_ColumnHeaderMouseClick;
            // 
            // btnFiltrele
            // 
            btnFiltrele.Location = new Point(341, 39);
            btnFiltrele.Name = "btnFiltrele";
            btnFiltrele.Size = new Size(75, 23);
            btnFiltrele.TabIndex = 3;
            btnFiltrele.Text = "Filtrele";
            btnFiltrele.UseVisualStyleBackColor = true;
            btnFiltrele.Click += btnFiltrele_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(342, 333);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(261, 333);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 23);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnManuelEkle
            // 
            btnManuelEkle.Location = new Point(180, 333);
            btnManuelEkle.Name = "btnManuelEkle";
            btnManuelEkle.Size = new Size(75, 23);
            btnManuelEkle.TabIndex = 6;
            btnManuelEkle.Text = "Ekle";
            btnManuelEkle.UseVisualStyleBackColor = true;
            btnManuelEkle.Click += btnManuelEkle_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(243, 362);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(114, 23);
            btnKapat.TabIndex = 7;
            btnKapat.Text = "Ana Menüye Dön";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // GelirForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKapat);
            Controls.Add(btnManuelEkle);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnFiltrele);
            Controls.Add(dgvSiparisler);
            Controls.Add(dtBitis);
            Controls.Add(dtBaslangic);
            Name = "GelirForm";
            Text = "GelirForm";
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private DataGridView dgvSiparisler;
        private Button btnFiltrele;
        private Button btnSil;
        private Button btnGuncelle;
        private Button btnManuelEkle;
        private Button btnKapat;
    }
}