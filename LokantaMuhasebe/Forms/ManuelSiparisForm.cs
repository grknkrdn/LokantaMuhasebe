using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class ManuelSiparisForm : Form
    {

        public Action SiparisEklendiktenSonra { get; set; }
        

        public ManuelSiparisForm()
        {
            InitializeComponent();
            this.Load += ManuelSiparisForm_Load;
            btnKapat.Click += (s, e) => this.Close();

        }

        private void ManuelSiparisForm_Load(object sender, EventArgs e)
        {
            using var db = new LokantaDbContext();

            cmbMasa.DataSource = db.Masalar.ToList();
            cmbMasa.DisplayMember = "MasaAdi";
            cmbMasa.ValueMember = "MasaId";

            cmbUrun.DataSource = db.Urunler.ToList();
            cmbUrun.DisplayMember = "UrunAdi";
            cmbUrun.ValueMember = "UrunID";

            dtTarih.Value = DateTime.Today;
        }





        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedItem == null || cmbUrun.SelectedItem == null || nudAdet.Value <= 0 || nudFiyat.Value <= 0)
            {
                MessageBox.Show("Lütfen tüm bilgileri eksiksiz giriniz.");
                return;
            }

            using var db = new LokantaDbContext();

            // Tarih ve saat birleştir
            DateTime seciliTarih = dtTarih.Value.Date;
            DateTime seciliSaat = dtSaat.Value;
            DateTime siparisTarihi = seciliTarih.Add(seciliSaat.TimeOfDay);

            var siparis = new Siparis
            {
                MasaId = ((Masa)cmbMasa.SelectedItem).MasaId,
                SiparisTarihi = siparisTarihi,
                Odendi = chkOdendi.Checked // <-- Burada ekle

            };


            db.Siparisler.Add(siparis);
            db.SaveChanges();

            var detay = new SiparisDetay
            {
                SiparisID = siparis.SiparisID,
                UrunID = ((Urun)cmbUrun.SelectedItem).UrunID,
                Adet = (int)nudAdet.Value,
                BirimFiyat = nudFiyat.Value,
                MasaId = ((Masa)cmbMasa.SelectedItem).MasaId // Bunu ekleyin!
            };


            db.SiparisDetaylari.Add(detay);
            db.SaveChanges();

            MessageBox.Show("✅ Sipariş başarıyla manuel olarak eklendi.");
            SiparisEklendiktenSonra?.Invoke();
            this.Close();
        }


    }
}
