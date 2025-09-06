using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class SiparisForm : Form
    {
        private List<SiparisDetay> _geciciDetaylar = new List<SiparisDetay>();
        private int seciliSiparisID = -1;
        private string _siparisSortColumn = "SiparisID";
        private bool _sortAscending = false;


        public SiparisForm()
        {
            InitializeComponent();
            this.Load += SiparisForm_Load;

        }

        private void SiparisForm_Load(object sender, EventArgs e)
        {
            MasalariYukle();
            UrunleriYukle();
            SiparisleriListele();
            SifirlaDetayGrid();
            


        }

        private void MasalariYukle()
        {
            using var db = new LokantaDbContext();
            // Sadece aktif masaları getir
            cmbMasalar.DataSource = db.Masalar
                .Where(m => m.Durum) // "Aktif" alanı true olanlar
                .ToList();
            cmbMasalar.DisplayMember = "MasaAdi";
            cmbMasalar.ValueMember = "MasaId";
        }


        private void UrunleriYukle()
        {
            using var db = new LokantaDbContext();
            cbUrun.DataSource = db.Urunler.ToList();
            cbUrun.DisplayMember = "UrunAdi";
            cbUrun.ValueMember = "UrunID";
        }

        private void SifirlaDetayGrid()
        {
            dgvDetaylar.DataSource = null;
            dgvDetaylar.Rows.Clear();
            dgvDetaylar.Columns.Clear();
            dgvDetaylar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetaylar.MultiSelect = false;

            dgvDetaylar.Columns.Add("UrunID", "UrunID");
            dgvDetaylar.Columns["UrunID"].Visible = false;

            dgvDetaylar.Columns.Add("MasaAdi", "Masa Adı");
            dgvDetaylar.Columns.Add("UrunAdi", "Ürün Adı");
            dgvDetaylar.Columns.Add("Adet", "Adet");
            dgvDetaylar.Columns.Add("BirimFiyat", "Birim Fiyat");
            dgvDetaylar.Columns.Add("Toplam", "Toplam");

            dgvDetaylar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ToplamTutarGuncelle()
        {
            decimal toplam = _geciciDetaylar.Sum(d => d.Adet * d.BirimFiyat);

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cbUrun.SelectedItem is not Urun seciliUrun || cmbMasalar.SelectedItem is not Masa seciliMasa)
            {
                MessageBox.Show("Lütfen ürün ve masa seçin.");
                return;
            }

            int adet = (int)nudAdet.Value;
            decimal birimFiyat = seciliUrun.BirimFiyat;
            decimal toplam = adet * birimFiyat;

            dgvDetaylar.Rows.Add(
                seciliUrun.UrunID,
                seciliMasa.MasaAdi,
                seciliUrun.UrunAdi,
                adet,
                birimFiyat,
                toplam
            );

            _geciciDetaylar.Add(new SiparisDetay
            {
                UrunID = seciliUrun.UrunID,
                Adet = adet,
                BirimFiyat = birimFiyat,
                MasaId = seciliMasa.MasaId // EKLENDİ!
            });

            ToplamTutarGuncelle();
        }


        private void btnDetaySil_Click(object sender, EventArgs e)
        {
            if (dgvDetaylar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir ürün satırı seçin.");
                return;
            }

            var row = dgvDetaylar.SelectedRows[0];

            int urunId = Convert.ToInt32(row.Cells["UrunID"].Value);
            int adet = Convert.ToInt32(row.Cells["Adet"].Value);
            decimal birimFiyat = Convert.ToDecimal(row.Cells["BirimFiyat"].Value);

            var detay = _geciciDetaylar.FirstOrDefault(d =>
                d.UrunID == urunId &&
                d.Adet == adet &&
                d.BirimFiyat == birimFiyat
            );

            if (detay != null)
                _geciciDetaylar.Remove(detay);

            dgvDetaylar.Rows.Remove(row);
            ToplamTutarGuncelle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetaylar.Rows.Count == 0)
                {
                    MessageBox.Show("Kaydedilecek sipariş bulunamadı.");
                    return;
                }

                using var db = new LokantaDbContext();

                foreach (DataGridViewRow row in dgvDetaylar.Rows)
                {
                    if (row.IsNewRow) continue;

                    string masaAdi = row.Cells["MasaAdi"].Value?.ToString();
                    string urunAdi = row.Cells["UrunAdi"].Value?.ToString();
                    int adet = Convert.ToInt32(row.Cells["Adet"].Value);
                    decimal birimFiyat = Convert.ToDecimal(row.Cells["BirimFiyat"].Value);

                    var masa = db.Masalar.FirstOrDefault(m => m.MasaAdi == masaAdi);
                    var urun = db.Urunler.FirstOrDefault(u => u.UrunAdi == urunAdi);

                    if (masa == null || urun == null) continue;

                    var siparis = new Siparis
                    {
                        MasaId = masa.MasaId,
                        SiparisTarihi = DateTime.Now,
                        Odendi = false
                    };

                    db.Siparisler.Add(siparis);
                    db.SaveChanges();

                    db.SiparisDetaylari.Add(new SiparisDetay
                    {
                        SiparisID = siparis.SiparisID,
                        UrunID = urun.UrunID,
                        Adet = adet,
                        BirimFiyat = birimFiyat,
                        MasaId = masa.MasaId // Bunu ekleyin!
                    });
                }

                db.SaveChanges();
                MessageBox.Show("Siparişler başarıyla kaydedildi.");

                dgvDetaylar.Rows.Clear();
                _geciciDetaylar.Clear();
                SiparisleriListele();
                ToplamTutarGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliSiparisID <= 0)
            {
                MessageBox.Show("Lütfen silmek için bir sipariş seçin.");
                return;
            }

            var onay = MessageBox.Show("Siparişi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo);
            if (onay != DialogResult.Yes) return;

            using var db = new LokantaDbContext();
            var siparis = db.Siparisler.Find(seciliSiparisID);

            if (siparis != null)
            {
                db.SiparisDetaylari.RemoveRange(db.SiparisDetaylari.Where(x => x.SiparisID == siparis.SiparisID));
                db.Siparisler.Remove(siparis);
                db.SaveChanges();
                MessageBox.Show("Sipariş silindi.");
            }

            SiparisleriListele();
            seciliSiparisID = -1;
        }

        private void btnOdeme_Click(object sender, EventArgs e)
        {
            if (seciliSiparisID <= 0)
            {
                MessageBox.Show("Lütfen bir sipariş seçin.");
                return;
            }

            using var db = new LokantaDbContext();
            var siparis = db.Siparisler.Find(seciliSiparisID);
            if (siparis != null && !siparis.Odendi)
            {
                siparis.Odendi = true;
                db.SaveChanges();
                MessageBox.Show("Ödeme tamamlandı.");
                SiparisleriListele();
            }
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSiparisler.Rows[e.RowIndex];
                if (int.TryParse(row.Cells["SiparisID"].Value?.ToString(), out int id))
                {
                    seciliSiparisID = id;
                }
            }
        }

        private void SiparisleriListele()
        {
            using var db = new LokantaDbContext();

            DateTime baslangic = DateTime.Today;
            DateTime bitis = baslangic.AddDays(1);

            var siparisListesi = db.Siparisler
                .Where(s => s.SiparisTarihi >= baslangic && s.SiparisTarihi < bitis) // Sadece bugünün siparişleri
                .Select(s => new
                {
                    s.SiparisID,
                    MasaAdi = s.Masa.MasaAdi,
                    Urunler = s.SiparisDetaylari.Select(d => d.Urun.UrunAdi).ToList(),
                    ToplamTutar = s.SiparisDetaylari.Sum(d => d.Adet * d.BirimFiyat),
                    s.SiparisTarihi,
                    s.Odendi
                })
                .AsEnumerable()
                .Select(s => new
                {
                    s.SiparisID,
                    s.MasaAdi,
                    Urunler = string.Join(", ", s.Urunler),
                    s.ToplamTutar,
                    s.SiparisTarihi,
                    s.Odendi
                })
                .ToList();

            // Sortlama (mevcut kodunuz değişmedi)
            switch (_siparisSortColumn)
            {
                case "MasaAdi":
                    siparisListesi = _sortAscending
                        ? siparisListesi.OrderBy(x => x.MasaAdi).ThenBy(x => x.SiparisID).ToList()
                        : siparisListesi.OrderByDescending(x => x.MasaAdi).ThenByDescending(x => x.SiparisID).ToList();
                    break;
                case "Urunler":
                    siparisListesi = _sortAscending
                        ? siparisListesi.OrderBy(x => x.Urunler).ThenBy(x => x.SiparisID).ToList()
                        : siparisListesi.OrderByDescending(x => x.Urunler).ThenByDescending(x => x.SiparisID).ToList();
                    break;
                case "ToplamTutar":
                    siparisListesi = _sortAscending
                        ? siparisListesi.OrderBy(x => x.ToplamTutar).ThenBy(x => x.SiparisID).ToList()
                        : siparisListesi.OrderByDescending(x => x.ToplamTutar).ThenByDescending(x => x.SiparisID).ToList();
                    break;
                case "SiparisTarihi":
                    siparisListesi = _sortAscending
                        ? siparisListesi.OrderBy(x => x.SiparisTarihi).ThenBy(x => x.SiparisID).ToList()
                        : siparisListesi.OrderByDescending(x => x.SiparisTarihi).ThenByDescending(x => x.SiparisID).ToList();
                    break;
                default:
                    siparisListesi = _sortAscending
                        ? siparisListesi.OrderBy(x => x.SiparisID).ToList()
                        : siparisListesi.OrderByDescending(x => x.SiparisID).ToList();
                    break;
            }

            dgvSiparisler.DataSource = siparisListesi;
            dgvSiparisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparisler.MultiSelect = false;
        }





        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDetaylar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bilinçli olarak boş bırakıldı
        }

        private void dgvSiparisler_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string clickedColumn = dgvSiparisler.Columns[e.ColumnIndex].DataPropertyName;

            if (_siparisSortColumn == clickedColumn)
                _sortAscending = !_sortAscending;
            else
            {
                _siparisSortColumn = clickedColumn;
                _sortAscending = true;
            }
           

            SiparisleriListele();
        }


    }
}
