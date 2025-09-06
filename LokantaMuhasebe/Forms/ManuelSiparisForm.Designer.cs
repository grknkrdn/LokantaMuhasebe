namespace LokantaMuhasebe.Forms
{
    partial class ManuelSiparisForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbMasa;
        private ComboBox cmbUrun;
        private NumericUpDown nudAdet;
        private NumericUpDown nudFiyat;
        private Button btnEkle;
        private Button btnKapat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbMasa = new ComboBox();
            cmbUrun = new ComboBox();
            nudAdet = new NumericUpDown();
            nudFiyat = new NumericUpDown();
            btnEkle = new Button();
            btnKapat = new Button();
            dtTarih = new DateTimePicker();
            dtSaat = new DateTimePicker();
            chkOdendi = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            SuspendLayout();
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.Location = new Point(30, 30);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(200, 23);
            cmbMasa.TabIndex = 0;
            cmbMasa.Click += ManuelSiparisForm_Load;
            // 
            // cmbUrun
            // 
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrun.Location = new Point(30, 70);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(200, 23);
            cmbUrun.TabIndex = 1;
            cmbUrun.Click += ManuelSiparisForm_Load;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(30, 99);
            nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(120, 23);
            nudAdet.TabIndex = 2;
            nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudFiyat
            // 
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Location = new Point(30, 128);
            nudFiyat.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(120, 23);
            nudFiyat.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(30, 248);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(90, 30);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Siparişi Ekle";
            btnEkle.Click += btnEkle_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(140, 248);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(90, 30);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Kapat";
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(30, 200);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(200, 23);
            dtTarih.TabIndex = 7;
            // 
            // dtSaat
            // 
            dtSaat.Format = DateTimePickerFormat.Time;
            dtSaat.Location = new Point(30, 171);
            dtSaat.Name = "dtSaat";
            dtSaat.ShowUpDown = true;
            dtSaat.Size = new Size(200, 23);
            dtSaat.TabIndex = 8;
            // 
            // chkOdendi
            // 
            chkOdendi.AutoSize = true;
            chkOdendi.Location = new Point(156, 132);
            chkOdendi.Name = "chkOdendi";
            chkOdendi.Size = new Size(65, 19);
            chkOdendi.TabIndex = 9;
            chkOdendi.Text = "Ödendi";
            chkOdendi.UseVisualStyleBackColor = true;
            // 
            // ManuelSiparisForm
            // 
            ClientSize = new Size(280, 290);
            Controls.Add(chkOdendi);
            Controls.Add(dtSaat);
            Controls.Add(dtTarih);
            Controls.Add(cmbMasa);
            Controls.Add(cmbUrun);
            Controls.Add(nudAdet);
            Controls.Add(nudFiyat);
            Controls.Add(btnEkle);
            Controls.Add(btnKapat);
            Name = "ManuelSiparisForm";
            Text = "Manuel Sipariş Girişi";
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ResumeLayout(false);
            PerformLayout();



        }
        private DateTimePicker dtTarih;
        private DateTimePicker dtSaat;
        private CheckBox chkOdendi;
    }
}
