using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class GunSonuForm : Form
    {
        public GunSonuForm()
        {
            InitializeComponent();
            dtGunSonuTarih.Value = DateTime.Today;
            
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            DateTime seciliTarih = dtGunSonuTarih.Value.Date;
            DateTime sonrakiGun = seciliTarih.AddDays(1);

            using (var db = new LokantaDbContext())
            {
                // ✅ GÜN İÇİNDEKİ TÜM SİPARİŞLERDEN GELEN GERÇEK GELİR
                decimal gelir = db.SiparisDetaylari
                     .Where(d =>
                     d.Siparis.SiparisTarihi >= seciliTarih &&
                     d.Siparis.SiparisTarihi < sonrakiGun &&
                     d.Siparis.Odendi == true)
                  .Sum(d => d.Adet * d.BirimFiyat);


                // LABEL
                lblGelir.Text = $"Toplam Gelir: {gelir:N2} ₺";


                // ÇOK SATAN ÜRÜN
                var enCokSatan = db.SiparisDetaylari
                    .Where(d => d.Siparis.SiparisTarihi >= seciliTarih && d.Siparis.SiparisTarihi < sonrakiGun)
                    .GroupBy(d => d.Urun.UrunAdi)
                    .Select(g => new { UrunAdi = g.Key, ToplamAdet = g.Sum(x => x.Adet) })
                    .OrderByDescending(g => g.ToplamAdet)
                    .FirstOrDefault();

                lblCokSatan.Text = enCokSatan != null
                    ? $"En Çok Satan: {enCokSatan.UrunAdi} ({enCokSatan.ToplamAdet} adet)"
                    : "En Çok Satan: Veri yok";

                int siparisSayisi = db.Siparisler
                    .Count(s => s.SiparisTarihi >= seciliTarih && s.SiparisTarihi < sonrakiGun);

                lblAktifSiparis.Text = $"Toplam Sipariş: {siparisSayisi} adet";


                // Ödemesi alınmış siparişlerin detaylarını getir
                var odenmisSiparisler = db.SiparisDetaylari
                    .Where(d =>
                        d.Siparis.SiparisTarihi >= seciliTarih &&
                        d.Siparis.SiparisTarihi < sonrakiGun &&
                        d.Siparis.Odendi == true)
                    .Select(d => new
                    {
                        d.Siparis.SiparisID,
                        MasaAdi = d.Siparis.Masa.MasaAdi,
                        UrunAdi = d.Urun.UrunAdi,
                        Adet = d.Adet,
                        ToplamTutar = d.Adet * d.BirimFiyat
                    })
                    .OrderBy(d => d.SiparisID)
                    .ToList();

                dgvGunSonu.DataSource = odenmisSiparisler;



                // 🔁 VARSA O GÜNE AİT GÜN SONU GELİRİ BUL
                var kapanis = db.KasaHareketleri
                 .FirstOrDefault(x =>
                  x.Aciklama.Contains("Gün Sonu Otomatik Kapanış") &&
                  x.Tarih == seciliTarih);





                if (gelir != 0)
                {
                    if (kapanis != null)
                    {
                        kapanis.Tutar = gelir;
                        // kapanis.Tarih = seciliTarih; // İstersen güncel zamanı da yazabilirsin, ama genellikle sabit kalmalı
                        db.SaveChanges();
                        MessageBox.Show("🔄 Gün sonu geliri güncellendi ve kasaya kaydedildi.");
                        

                    }
                    else
                    {
                        var yeniKapanis = new KasaHareket
                        {
                            Tarih = seciliTarih, 
                            Aciklama = $"Gün Sonu Otomatik Kapanış ({seciliTarih:dd.MM.yyyy})",
                            Tutar = gelir,
                            Tur = "Gelir"
                        };

                        try
                        {
                            db.KasaHareketleri.Add(yeniKapanis);
                            db.SaveChanges();
                            MessageBox.Show("🔄 Gün sonu geliri kasaya kaydedildi.");
                           

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Kasa kaydı eklenirken hata oluştu: " + ex.Message);
                        }

                    }

                }

            }
        }





        private void GunSonuForm_Load(object sender, EventArgs e)
        {
            dtGunSonuTarih.Value = DateTime.Today;

            // Bu satırları ekle:
            lblGelir.Text = "Toplam Gelir : 0 ₺";
            lblCokSatan.Text = "En çok Satan : 0 ₺";
            lblAktifSiparis.Text = "Aktif Sipariş : 0 ₺";
        }


        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUrunBazRapor_Click(object sender, EventArgs e)
        {
            DateTime seciliTarih = dtGunSonuTarih.Value.Date;
            DateTime sonrakiGun = seciliTarih.AddDays(1);

            using (var db = new LokantaDbContext())
            {
                // O gün satılan ürünlerin toplamı ve toplam geliri
                var urunBazRapor = db.SiparisDetaylari
                    .Where(d =>
                        d.Siparis.SiparisTarihi >= seciliTarih &&
                        d.Siparis.SiparisTarihi < sonrakiGun &&
                        d.Siparis.Odendi == true)
                    .GroupBy(d => d.Urun.UrunAdi)
                    .Select(g => new
                    {
                        UrunAdi = g.Key,
                        ToplamAdet = g.Sum(x => x.Adet),
                        ToplamGelir = g.Sum(x => x.Adet * x.BirimFiyat)
                    })
                    .OrderByDescending(x => x.ToplamAdet)
                    .ToList();

                dgvGunSonu.DataSource = urunBazRapor;
            }
        }

    }
}
