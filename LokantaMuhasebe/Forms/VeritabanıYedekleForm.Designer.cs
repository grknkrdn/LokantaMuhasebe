namespace LokantaMuhasebe.Forms
{
    partial class VeritabanıYedekleForm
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
            btnBrowse = new Button();
            btnBackup = new Button();
            txtBackupPath = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtRestorePath = new TextBox();
            btnRestoreBrowse = new Button();
            btnRestore = new Button();
            btnKapat = new Button();
            SuspendLayout();
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(238, 176);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(160, 23);
            btnBrowse.TabIndex = 0;
            btnBrowse.Text = "Yedekleme Yolunu Seç";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += BtnBrowse_Click;
            // 
            // btnBackup
            // 
            btnBackup.Location = new Point(238, 205);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(160, 23);
            btnBackup.TabIndex = 1;
            btnBackup.Text = "Yedekle";
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += BtnBackup_Click;
            // 
            // txtBackupPath
            // 
            txtBackupPath.Location = new Point(238, 147);
            txtBackupPath.Name = "txtBackupPath";
            txtBackupPath.Size = new Size(137, 23);
            txtBackupPath.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(238, 129);
            label1.Name = "label1";
            label1.Size = new Size(125, 15);
            label1.TabIndex = 3;
            label1.Text = "Yedekleme Dosya Yolu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(445, 129);
            label2.Name = "label2";
            label2.Size = new Size(138, 15);
            label2.TabIndex = 4;
            label2.Text = "Geri Yükleme Dosya Yolu";
            // 
            // txtRestorePath
            // 
            txtRestorePath.Location = new Point(445, 147);
            txtRestorePath.Name = "txtRestorePath";
            txtRestorePath.Size = new Size(138, 23);
            txtRestorePath.TabIndex = 5;
            // 
            // btnRestoreBrowse
            // 
            btnRestoreBrowse.Location = new Point(445, 176);
            btnRestoreBrowse.Name = "btnRestoreBrowse";
            btnRestoreBrowse.Size = new Size(154, 23);
            btnRestoreBrowse.TabIndex = 6;
            btnRestoreBrowse.Text = "Geri Yükleme Yolunu Seç";
            btnRestoreBrowse.UseVisualStyleBackColor = true;
            btnRestoreBrowse.Click += BtnRestoreBrowse_Click;
            // 
            // btnRestore
            // 
            btnRestore.Location = new Point(445, 205);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(154, 23);
            btnRestore.TabIndex = 7;
            btnRestore.Text = "Geri Yükle";
            btnRestore.UseVisualStyleBackColor = true;
            btnRestore.Click += BtnRestore_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(367, 258);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(127, 23);
            btnKapat.TabIndex = 8;
            btnKapat.Text = "Ana Menüye Dön";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // VeritabanıYedekleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKapat);
            Controls.Add(btnRestore);
            Controls.Add(btnRestoreBrowse);
            Controls.Add(txtRestorePath);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBackupPath);
            Controls.Add(btnBackup);
            Controls.Add(btnBrowse);
            Name = "VeritabanıYedekleForm";
            Text = "VeritabanıYedekleForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBrowse;
        private Button btnBackup;
        private TextBox txtBackupPath;
        private Label label1;
        private Label label2;
        private TextBox txtRestorePath;
        private Button btnRestoreBrowse;
        private Button btnRestore;
        private Button btnKapat;
    }
}