namespace LokantaMuhasebe.Forms
{
    partial class CiroGrafikForm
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
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            dtBaslangic = new DateTimePicker();
            dtBitis = new DateTimePicker();
            btnGelir = new Button();
            btnGider = new Button();
            btnYemekDetay = new Button();
            btnDetayGider = new Button();
            btnKapat = new Button();
            ChartGrafik = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // dtBaslangic
            // 
            dtBaslangic.Location = new Point(175, 23);
            dtBaslangic.Name = "dtBaslangic";
            dtBaslangic.Size = new Size(200, 23);
            dtBaslangic.TabIndex = 0;
            // 
            // dtBitis
            // 
            dtBitis.Location = new Point(381, 23);
            dtBitis.Name = "dtBitis";
            dtBitis.Size = new Size(200, 23);
            dtBitis.TabIndex = 1;
            // 
            // btnGelir
            // 
            btnGelir.Location = new Point(175, 63);
            btnGelir.Name = "btnGelir";
            btnGelir.Size = new Size(200, 23);
            btnGelir.TabIndex = 2;
            btnGelir.Text = "Geliri Hesapla";
            btnGelir.UseVisualStyleBackColor = true;
            // 
            // btnGider
            // 
            btnGider.Location = new Point(381, 63);
            btnGider.Name = "btnGider";
            btnGider.Size = new Size(200, 23);
            btnGider.TabIndex = 3;
            btnGider.Text = "Gideri Hesapla";
            btnGider.UseVisualStyleBackColor = true;
            // 
            // btnYemekDetay
            // 
            btnYemekDetay.Location = new Point(175, 92);
            btnYemekDetay.Name = "btnYemekDetay";
            btnYemekDetay.Size = new Size(200, 23);
            btnYemekDetay.TabIndex = 4;
            btnYemekDetay.Text = "Yemek Satışı Detayları";
            btnYemekDetay.UseVisualStyleBackColor = true;
            btnYemekDetay.Click += btnYemekDetay_Click;
            // 
            // btnDetayGider
            // 
            btnDetayGider.Location = new Point(381, 92);
            btnDetayGider.Name = "btnDetayGider";
            btnDetayGider.Size = new Size(200, 23);
            btnDetayGider.TabIndex = 5;
            btnDetayGider.Text = "Detaylı Gider Hesapla";
            btnDetayGider.UseVisualStyleBackColor = true;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(668, 415);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(120, 23);
            btnKapat.TabIndex = 6;
            btnKapat.Text = "Ana Menüye Dön";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // ChartGrafik
            // 
            ChartGrafik.InitialRotation = 0D;
            ChartGrafik.IsClockwise = true;
            ChartGrafik.Location = new Point(110, 121);
            ChartGrafik.MaxAngle = 360D;
            ChartGrafik.MaxValue = double.NaN;
            ChartGrafik.MinValue = 0D;
            ChartGrafik.Name = "ChartGrafik";
            ChartGrafik.Size = new Size(518, 325);
            ChartGrafik.TabIndex = 7;
            // 
            // CiroGrafikForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ChartGrafik);
            Controls.Add(btnKapat);
            Controls.Add(btnDetayGider);
            Controls.Add(btnYemekDetay);
            Controls.Add(btnGider);
            Controls.Add(btnGelir);
            Controls.Add(dtBitis);
            Controls.Add(dtBaslangic);
            Name = "CiroGrafikForm";
            Text = "CiroGrafikForm";
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private DateTimePicker dtBaslangic;
        private DateTimePicker dtBitis;
        private Button btnGelir;
        private Button btnGider;
        private Button btnYemekDetay;
        private Button btnDetayGider;
        private Button btnKapat;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart ChartGrafik;
    }
}