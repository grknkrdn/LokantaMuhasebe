using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class SiparisGuncelleForm : Form
    {
        private readonly int _siparisId;
        public Action GuncellemedenSonra { get; set; }

        public SiparisGuncelleForm(int siparisId)
        {
            InitializeComponent();
            _siparisId = siparisId;
            this.Load += SiparisGuncelleForm_Load;
        }

        private void SiparisGuncelleForm_Load(object sender, EventArgs e)
        {
            using var db = new LokantaDbContext();

            cmbMasa.DataSource = db.Masalar.ToList();
            cmbMasa.DisplayMember = "MasaAdi";
            cmbMasa.ValueMember = "MasaId";

            cmbUrun.DataSource = db.Urunler.ToList();
            cmbUrun.DisplayMember = "UrunAdi";
            cmbUrun.ValueMember = "UrunID";

            var siparis = db.Siparisler
                .Where(s => s.SiparisID == _siparisId)
                .Select(s => new
                {
                    s.MasaId,
                    s.SiparisTarihi,
                    s.Odendi, // <-- ekle
                    Detay = s.SiparisDetaylari.FirstOrDefault()
                }).FirstOrDefault();

            if (siparis == null) return;

            cmbMasa.SelectedValue = siparis.MasaId;
            cmbUrun.SelectedValue = siparis.Detay?.UrunID;
            nudAdet.Value = siparis.Detay?.Adet ?? 1;
            nudFiyat.Value = siparis.Detay?.BirimFiyat ?? 0;
            dtTarih.Value = siparis.SiparisTarihi;
            dtSaat.Value = siparis.SiparisTarihi;
            chkOdeme.Checked = siparis.Odendi; // <-- ekle
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            using var db = new LokantaDbContext();
            var siparis = db.Siparisler.Find(_siparisId);

            if (siparis == null)
            {
                MessageBox.Show("Sipariş bulunamadı.");
                return;
            }

            DateTime tamTarih = dtTarih.Value.Date + dtSaat.Value.TimeOfDay;

            // Ana sipariş bilgileri
            siparis.MasaId = (int)cmbMasa.SelectedValue;
            siparis.SiparisTarihi = tamTarih;
            siparis.Odendi = chkOdeme.Checked; // <-- ÖNEMLİ SATIR

            // Eski detayları sil
            var detaylar = db.SiparisDetaylari.Where(d => d.SiparisID == _siparisId);
            db.SiparisDetaylari.RemoveRange(detaylar);

            // Yeni detay
            db.SiparisDetaylari.Add(new SiparisDetay
            {
                SiparisID = _siparisId,
                UrunID = (int)cmbUrun.SelectedValue,
                Adet = (int)nudAdet.Value,
                BirimFiyat = nudFiyat.Value,
                MasaId = (int)cmbMasa.SelectedValue // Bunu ekleyin!
            });


            db.SaveChanges();
            MessageBox.Show("Sipariş güncellendi.");
            GuncellemedenSonra?.Invoke();
            this.Close();
        }


        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

   


       }
    }
