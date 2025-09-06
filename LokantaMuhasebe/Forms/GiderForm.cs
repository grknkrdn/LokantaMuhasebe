using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class GiderForm : Form
    {
        private int _seciliGiderId = -1;

        public GiderForm()
        {
            InitializeComponent();
            cmbKategori.Items.AddRange(new[] { "Tedarik", "Fatura", "Diğer" });
            cmbKategori.SelectedIndex = 0;
            dtTarih.Value = DateTime.Today;
            Listele();
        }

        private void Listele()
        {
            using var db = new LokantaDbContext();
            var liste = db.Giderler
                .OrderByDescending(g => g.Tarih)
                .Select(g => new
                {
                    g.GiderID,
                    g.Baslik,
                    g.Aciklama,
                    g.Kategori,
                    g.Tutar,
                    g.Tarih
                })
                .ToList();

            dgvGiderler.DataSource = liste;
            dgvGiderler.Columns["GiderID"].Visible = false;
            dgvGiderler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void Filtrele()
        {
            DateTime baslangic = dtBaslangic.Value.Date;
            DateTime bitis = dtBitis.Value.Date.AddDays(1).AddTicks(-1); // Bitiş gününü dahil etmek için

            using var db = new LokantaDbContext();
            var liste = db.Giderler
                .Where(g => g.Tarih >= baslangic && g.Tarih <= bitis)
                .OrderByDescending(g => g.Tarih)
                .Select(g => new
                {
                    g.GiderID,
                    g.Baslik,
                    g.Aciklama,
                    g.Kategori,
                    g.Tutar,
                    g.Tarih
                })
                .ToList();

            dgvGiderler.DataSource = liste;
            dgvGiderler.Columns["GiderID"].Visible = false;
            dgvGiderler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }



        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) || nudTutar.Value <= 0)
            {
                MessageBox.Show("Başlık ve Tutar alanları zorunludur.");
                return;
            }

            using var db = new LokantaDbContext();
            var gider = new Gider
            {
                Baslik = txtBaslik.Text.Trim(),
                Aciklama = txtAciklama.Text.Trim(),
                Tutar = nudTutar.Value,
                Tarih = dtTarih.Value,
                Kategori = cmbKategori.SelectedItem.ToString()
            };

            db.Giderler.Add(gider);
            db.SaveChanges();
            MessageBox.Show("Gider başarıyla kaydedildi.");
            Temizle();
            Listele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliGiderId <= 0)
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçin.");
                return;
            }

            using var db = new LokantaDbContext();
            var gider = db.Giderler.Find(_seciliGiderId);
            if (gider != null)
            {
                db.Giderler.Remove(gider);
                db.SaveChanges();
                MessageBox.Show("Gider silindi.");
                Temizle();
                Listele();
            }
        }

        private void dgvGiderler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvGiderler.Rows[e.RowIndex];
                _seciliGiderId = Convert.ToInt32(row.Cells["GiderID"].Value);
                txtBaslik.Text = row.Cells["Baslik"].Value?.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString();
                cmbKategori.SelectedItem = row.Cells["Kategori"].Value?.ToString();
                nudTutar.Value = Convert.ToDecimal(row.Cells["Tutar"].Value);
                dtTarih.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
            }
        }

        private void Temizle()
        {
            txtBaslik.Clear();
            txtAciklama.Clear();
            nudTutar.Value = 1;
            cmbKategori.SelectedIndex = 0;
            dtTarih.Value = DateTime.Today;
            _seciliGiderId = -1;
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvGiderler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bir kayıt seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Başlık alanı boş olamaz.");
                return;
            }

            int giderId = Convert.ToInt32(dgvGiderler.CurrentRow.Cells["GiderID"].Value);

            using var db = new LokantaDbContext();
            var gider = db.Giderler.Find(giderId);
            if (gider == null)
            {
                MessageBox.Show("Gider kaydı bulunamadı.");
                return;
            }

            gider.Baslik = txtBaslik.Text.Trim();
            gider.Aciklama = txtAciklama.Text.Trim();
            gider.Tutar = nudTutar.Value;
            gider.Kategori = cmbKategori.SelectedItem?.ToString() ?? "Diğer";
            gider.Tarih = dtTarih.Value.Date; // Sadece tarihi al, saat 00:00:00 olur

            db.SaveChanges();
            MessageBox.Show("Gider başarıyla güncellendi.");
            Listele();
            Temizle();
        }


        private void btnKasayaEkle_Click(object sender, EventArgs e)
        {
            // DataGridView'da görünen (filtrelenmiş) giderleri al
            var giderler = dgvGiderler.Rows
                .Cast<DataGridViewRow>()
                .Where(r => r.Cells["GiderID"].Value != null)
                .Select(r => new
                {
                    GiderID = Convert.ToInt32(r.Cells["GiderID"].Value),
                    Baslik = r.Cells["Baslik"].Value?.ToString(),
                    Aciklama = r.Cells["Aciklama"].Value?.ToString(),
                    Kategori = r.Cells["Kategori"].Value?.ToString(),
                    Tutar = Convert.ToDecimal(r.Cells["Tutar"].Value),
                    Tarih = Convert.ToDateTime(r.Cells["Tarih"].Value)
                })
                .ToList();

            if (!giderler.Any())
            {
                MessageBox.Show("Kasaya aktarılacak gider bulunamadı.");
                return;
            }

            // Ay ve kategoriye göre grupla
            var aylikGiderler = giderler
                .GroupBy(g => new { Yil = g.Tarih.Year, Ay = g.Tarih.Month, g.Kategori })
                .Select(grp => new
                {
                    Yil = grp.Key.Yil,
                    Ay = grp.Key.Ay,
                    Kategori = grp.Key.Kategori,
                    ToplamTutar = grp.Sum(x => x.Tutar),
                    SonTarih = grp.Max(x => x.Tarih)
                })
                .ToList();

            using var db = new LokantaDbContext();

            foreach (var gider in aylikGiderler)
            {
                string aciklama = $"Aylık Gider - {gider.Kategori} ({gider.Ay:00}.{gider.Yil})";

                // Daha önce kasaya yazılmış mı kontrol et
                var mevcut = db.KasaHareketleri.FirstOrDefault(k =>
                    k.Aciklama == aciklama &&
                    k.Tur == "Gider");

                if (mevcut != null)
                {
                    // 🔁 Güncelleme
                    mevcut.Tutar = gider.ToplamTutar;
                    mevcut.Tarih = gider.SonTarih;
                }
                else
                {
                    // ➕ Yeni kayıt
                    var yeni = new KasaHareket
                    {
                        Tarih = gider.SonTarih,
                        Aciklama = aciklama,
                        Tutar = gider.ToplamTutar,
                        Tur = "Gider"
                    };

                    db.KasaHareketleri.Add(yeni);
                }
            }

            db.SaveChanges();
            MessageBox.Show("Görünür giderler kasaya başarıyla aktarıldı.");
        }


        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            Filtrele();
        }
    }
}
