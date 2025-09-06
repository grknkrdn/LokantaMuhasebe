using System;
using System.Linq;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.VisualElements; // Bunu ekleyin
using LiveChartsCore.SkiaSharpView.VisualElements; // Bunu da ekleyin
using LokantaMuhasebe.Data;

namespace LokantaMuhasebe.Forms
{
    public partial class CiroGrafikForm : Form
    {
        public CiroGrafikForm()
        {
            InitializeComponent();
            btnGelir.Click += BtnGelir_Click;
            btnGider.Click += BtnGider_Click;

            btnDetayGider.Click += BtnYemekDetay_Click;
        }

        private void SetChartTitle(string title)
        {
            ChartGrafik.Title = new LabelVisual { Text = title };
        }

        private void BtnGelir_Click(object sender, EventArgs e)
        {
            DateTime bas = dtBaslangic.Value.Date;
            DateTime bit = dtBitis.Value.Date.AddDays(1);

            using var db = new LokantaDbContext();
            var gelirler = db.KasaHareketleri
                .Where(k => k.Tur == "Gelir" && k.Tarih >= bas && k.Tarih < bit)
                .GroupBy(k => k.Aciklama)
                .Select(g => new { Aciklama = g.Key, Toplam = g.Sum(x => x.Tutar) })
                .ToList();

            ChartGrafik.Series = gelirler
                .Select(g => new PieSeries<double> { Name = g.Aciklama, Values = new[] { (double)g.Toplam } })
                .ToArray();
            SetChartTitle("Gelir Dağılımı");
        }

        private void BtnGider_Click(object sender, EventArgs e)
        {
            DateTime bas = dtBaslangic.Value.Date;
            DateTime bit = dtBitis.Value.Date.AddDays(1);

            using var db = new LokantaDbContext();
            var giderler = db.KasaHareketleri
                .Where(k => k.Tur == "Gider" && k.Tarih >= bas && k.Tarih < bit)
                .GroupBy(k => k.Aciklama)
                .Select(g => new { Aciklama = g.Key, Toplam = g.Sum(x => x.Tutar) })
                .ToList();

            ChartGrafik.Series = giderler
                .Select(g => new PieSeries<double> { Name = g.Aciklama, Values = new[] { (double)g.Toplam } })
                .ToArray();
            SetChartTitle("Gider Dağılımı");
        }



        private void BtnYemekDetay_Click(object sender, EventArgs e)
        {
            DateTime bas = dtBaslangic.Value.Date;
            DateTime bit = dtBitis.Value.Date.AddDays(1);

            using var db = new LokantaDbContext();
            var detayGider = db.Giderler
                .Where(g => g.Tarih >= bas && g.Tarih < bit)
                .GroupBy(g => g.Baslik) // Kategori yerine Başlık ile grupla
                .Select(g => new { Baslik = g.Key, Toplam = g.Sum(x => x.Tutar) })
                .ToList();

            ChartGrafik.Series = detayGider
                .Select(g => new PieSeries<double> { Name = g.Baslik, Values = new[] { (double)g.Toplam } })
                .ToArray();
            SetChartTitle("Başlık Bazlı Gider");
        }


        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnYemekDetay_Click(object sender, EventArgs e)
        {
            DateTime bas = dtBaslangic.Value.Date;
            DateTime bit = dtBitis.Value.Date.AddDays(1);

            using var db = new LokantaDbContext();

            // Sadece yemek satışları (sipariş detayları)
            var urunSatislari = db.Siparisler
                .Where(s => s.SiparisTarihi >= bas && s.SiparisTarihi < bit)
                .SelectMany(s => s.SiparisDetaylari)
                .GroupBy(d => d.Urun.UrunAdi)
                .Select(g => new
                {
                    UrunAdi = g.Key,
                    Adet = g.Sum(x => x.Adet),
                    ToplamGelir = g.Sum(x => x.Adet * x.BirimFiyat)
                })
                .ToList();

            ChartGrafik.Series = urunSatislari
                .Select(u => new PieSeries<double>
                {
                    Name = $"{u.UrunAdi} ({u.Adet} adet, {u.ToplamGelir:C2})",
                    Values = new[] { (double)u.ToplamGelir }
                })
                .ToArray();

            SetChartTitle("Satış Detayları");
        }

    }
}
