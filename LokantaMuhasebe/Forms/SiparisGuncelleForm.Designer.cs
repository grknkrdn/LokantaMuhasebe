namespace LokantaMuhasebe.Forms
{
    partial class SiparisGuncelleForm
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
        /// 

        private void InitializeComponent()
        {
            cmbMasa = new ComboBox();
            cmbUrun = new ComboBox();
            nudAdet = new NumericUpDown();
            nudFiyat = new NumericUpDown();
            dtTarih = new DateTimePicker();
            dtSaat = new DateTimePicker();
            btnKaydet = new Button();
            btnIptal = new Button();
            chkOdeme = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            SuspendLayout();
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.Location = new Point(178, 102);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(121, 23);
            cmbMasa.TabIndex = 0;
            // 
            // cmbUrun
            // 
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(319, 102);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(121, 23);
            cmbUrun.TabIndex = 1;
            // 
            // nudAdet
            // 
            nudAdet.Location = new Point(178, 131);
            nudAdet.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudAdet.Name = "nudAdet";
            nudAdet.Size = new Size(120, 23);
            nudAdet.TabIndex = 2;
            // 
            // nudFiyat
            // 
            nudFiyat.Location = new Point(320, 131);
            nudFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(120, 23);
            nudFiyat.TabIndex = 3;
            // 
            // dtTarih
            // 
            dtTarih.Location = new Point(177, 12);
            dtTarih.Name = "dtTarih";
            dtTarih.Size = new Size(200, 23);
            dtTarih.TabIndex = 4;
            // 
            // dtSaat
            // 
            dtSaat.Format = DateTimePickerFormat.Time;
            dtSaat.Location = new Point(177, 41);
            dtSaat.Name = "dtSaat";
            dtSaat.Size = new Size(200, 23);
            dtSaat.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(177, 174);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(75, 23);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(258, 174);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(75, 23);
            btnIptal.TabIndex = 7;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            // 
            // chkOdeme
            // 
            chkOdeme.AutoSize = true;
            chkOdeme.Location = new Point(178, 77);
            chkOdeme.Name = "chkOdeme";
            chkOdeme.Size = new Size(65, 19);
            chkOdeme.TabIndex = 8;
            chkOdeme.Text = "Ödendi";
            chkOdeme.UseVisualStyleBackColor = true;
            // 
            // SiparisGuncelleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(556, 382);
            Controls.Add(chkOdeme);
            Controls.Add(btnIptal);
            Controls.Add(btnKaydet);
            Controls.Add(dtSaat);
            Controls.Add(dtTarih);
            Controls.Add(nudFiyat);
            Controls.Add(nudAdet);
            Controls.Add(cmbUrun);
            Controls.Add(cmbMasa);
            Name = "SiparisGuncelleForm";
            Text = "SiparisGuncelleForm";
            ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMasa;
        private ComboBox cmbUrun;
        private NumericUpDown nudAdet;
        private NumericUpDown nudFiyat;
        private DateTimePicker dtTarih;
        private DateTimePicker dtSaat;
        private Button btnKaydet;
        private Button btnIptal;
        private CheckBox chkOdeme;
    }
}