namespace LokantaMuhasebe.Forms
{
    partial class UrunForm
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
            txtUrunAdi = new TextBox();
            nudFiyat = new NumericUpDown();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            dgvUrunler = new DataGridView();
            toolTip1 = new ToolTip(components);
            btnAnaMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            SuspendLayout();
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(409, 118);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.PlaceholderText = "Ürün adı";
            txtUrunAdi.Size = new Size(127, 23);
            txtUrunAdi.TabIndex = 0;
            // 
            // nudFiyat
            // 
            nudFiyat.AccessibleDescription = "Fiyat (₺)";
            nudFiyat.Location = new Point(542, 118);
            nudFiyat.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(120, 23);
            nudFiyat.TabIndex = 1;
            toolTip1.SetToolTip(nudFiyat, "Fiyat (₺)");
            // 
            // btnEkle
            // 
            btnEkle.AccessibleDescription = "";
            btnEkle.AccessibleName = "";
            btnEkle.Location = new Point(393, 147);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(133, 23);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Yeni ürün ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(532, 147);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(139, 23);
            btnGuncelle.TabIndex = 3;
            btnGuncelle.Text = "Ürünü güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(393, 176);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(133, 23);
            btnSil.TabIndex = 4;
            btnSil.Text = "Ürünü sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // dgvUrunler
            // 
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Location = new Point(2, 12);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(371, 291);
            dgvUrunler.TabIndex = 5;
            dgvUrunler.CellClick += dgvUrunler_CellClick;
            // 
            // btnAnaMenu
            // 
            btnAnaMenu.Location = new Point(532, 176);
            btnAnaMenu.Name = "btnAnaMenu";
            btnAnaMenu.Size = new Size(139, 23);
            btnAnaMenu.TabIndex = 6;
            btnAnaMenu.Text = "Ana Menüye Dön";
            btnAnaMenu.UseVisualStyleBackColor = true;
            btnAnaMenu.Click += btnAnaMenu_Click;
            // 
            // UrunForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnaMenu);
            Controls.Add(dgvUrunler);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(nudFiyat);
            Controls.Add(txtUrunAdi);
            Name = "UrunForm";
            Text = "UrunForm";
            Load += UrunForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUrunAdi;
        private NumericUpDown nudFiyat;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private DataGridView dgvUrunler;
        private ToolTip toolTip1;
        private Button btnAnaMenu;
    }
}