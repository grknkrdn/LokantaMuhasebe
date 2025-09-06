using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class GelirForm : Form
    {
        private string _siparisSortColumn = "SiparisID";
        private bool _sortAscending = false;

        public GelirForm()
        {
            InitializeComponent();
            this.Load += GelirForm_Load;
        }

        private void GelirForm_Load(object sender, EventArgs e)
        {
            
            dtBaslangic.Value = DateTime.Today.AddDays(-7);
            dtBitis.Value = DateTime.Today;
            TumSiparisleriYukle();
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            TariheGoreSiparisleriYukle();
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

            // Son yüklenen veri türüne göre tekrar yükle
            if (_sonYuklemeTuru == YuklemeTuru.Tum)
                TumSiparisleriYukle();
            else
                TariheGoreSiparisleriYukle();
        }

        // Son yükleme türünü takip etmek için enum ve alan
        private enum YuklemeTuru { Tum, Tarih }
        private YuklemeTuru _sonYuklemeTuru = YuklemeTuru.Tum;

        private void TumSiparisleriYukle()
        {
            _sonYuklemeTuru = YuklemeTuru.Tum;
            using var db = new LokantaDbContext();
            var siparisListesi = db.Siparisler
                .OrderByDescending(s => s.SiparisTarihi)
                .Select(s => new
                {
                    s.SiparisID,
                    MasaAdi = s.Masa != null ? s.Masa.MasaAdi : "",
                    Urunler = string.Join(", ", s.SiparisDetaylari.Select(d => d.Urun.UrunAdi)),
                    ToplamTutar = s.SiparisDetaylari.Sum(d => d.Adet * d.BirimFiyat),
                    s.SiparisTarihi,
                    s.Odendi
                })
                .ToList();

            siparisListesi = Sirala(siparisListesi);
            dgvSiparisler.DataSource = siparisListesi;
            dgvSiparisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparisler.MultiSelect = false;
        }

        private void TariheGoreSiparisleriYukle()
        {
            _sonYuklemeTuru = YuklemeTuru.Tarih;
            using var db = new LokantaDbContext();
            DateTime baslangic = dtBaslangic.Value.Date;
            DateTime bitis = dtBitis.Value.Date.AddDays(1);

            var siparisListesi = db.Siparisler
                .Where(s => s.SiparisTarihi >= baslangic && s.SiparisTarihi < bitis)
                .OrderByDescending(s => s.SiparisTarihi)
                .Select(s => new
                {
                    s.SiparisID,
                    MasaAdi = s.Masa != null ? s.Masa.MasaAdi : "",
                    Urunler = string.Join(", ", s.SiparisDetaylari.Select(d => d.Urun.UrunAdi)),
                    ToplamTutar = s.SiparisDetaylari.Sum(d => d.Adet * d.BirimFiyat),
                    s.SiparisTarihi,
                    s.Odendi
                })
                .ToList();

            siparisListesi = Sirala(siparisListesi);
            dgvSiparisler.DataSource = siparisListesi;
            dgvSiparisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparisler.MultiSelect = false;
        }

        // Sıralama fonksiyonu
        // Sıralama fonksiyonunu generic yapın:
        private System.Collections.Generic.List<T> Sirala<T>(System.Collections.Generic.List<T> liste)
        {
            switch (_siparisSortColumn)
            {
                case "MasaAdi":
                    return _sortAscending
                        ? liste.OrderBy(x => x.GetType().GetProperty("MasaAdi")?.GetValue(x)).ThenBy(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList()
                        : liste.OrderByDescending(x => x.GetType().GetProperty("MasaAdi")?.GetValue(x)).ThenByDescending(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList();
                case "Urunler":
                    return _sortAscending
                        ? liste.OrderBy(x => x.GetType().GetProperty("Urunler")?.GetValue(x)).ThenBy(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList()
                        : liste.OrderByDescending(x => x.GetType().GetProperty("Urunler")?.GetValue(x)).ThenByDescending(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList();
                case "ToplamTutar":
                    return _sortAscending
                        ? liste.OrderBy(x => x.GetType().GetProperty("ToplamTutar")?.GetValue(x)).ThenBy(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList()
                        : liste.OrderByDescending(x => x.GetType().GetProperty("ToplamTutar")?.GetValue(x)).ThenByDescending(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList();
                case "SiparisTarihi":
                    return _sortAscending
                        ? liste.OrderBy(x => x.GetType().GetProperty("SiparisTarihi")?.GetValue(x)).ThenBy(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList()
                        : liste.OrderByDescending(x => x.GetType().GetProperty("SiparisTarihi")?.GetValue(x)).ThenByDescending(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList();
                default:
                    return _sortAscending
                        ? liste.OrderBy(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList()
                        : liste.OrderByDescending(x => x.GetType().GetProperty("SiparisID")?.GetValue(x)).ToList();
            }
        }


        private void btnManuelEkle_Click(object sender, EventArgs e)
        {
            var form = new ManuelSiparisForm();
            form.SiparisEklendiktenSonra = () => TariheGoreSiparisleriYukle();
            form.ShowDialog();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
                return;

            int id = (int)dgvSiparisler.CurrentRow.Cells["SiparisID"].Value;

            var onay = MessageBox.Show("Sipariş silinsin mi?", "Onay", MessageBoxButtons.YesNo);
            if (onay != DialogResult.Yes) return;

            using var db = new LokantaDbContext();
            var siparis = db.Siparisler.Find(id);
            if (siparis != null)
            {
                db.SiparisDetaylari.RemoveRange(db.SiparisDetaylari.Where(x => x.SiparisID == id));
                db.Siparisler.Remove(siparis);
                db.SaveChanges();
                MessageBox.Show("Sipariş silindi.");
            }

            TariheGoreSiparisleriYukle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek siparişi seçin.");
                return;
            }

            int siparisId = (int)dgvSiparisler.CurrentRow.Cells["SiparisID"].Value;
            var form = new SiparisGuncelleForm(siparisId);
            form.GuncellemedenSonra = () => TariheGoreSiparisleriYukle();
            form.ShowDialog();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
