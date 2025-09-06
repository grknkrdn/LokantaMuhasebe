using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class KasaForm : Form
    {
        public KasaForm()
        {
            InitializeComponent();
            dtBaslangic.Value = DateTime.Today.AddDays(-7);
            dtBitis.Value = DateTime.Today;
            HareketleriYukle();
            dgvKasa.CellClick += dgvKasa_CellClick;
        }

        private void HareketleriYukle()
        {
            var baslangic = dtBaslangic.Value.Date;
            var bitis = dtBitis.Value.Date.AddDays(1); // gün sonu dahil

            try
            {
                using (var db = new LokantaDbContext())
                {
                    var hareketler = db.KasaHareketleri
                        .Where(h => h.Tarih >= baslangic && h.Tarih < bitis)
                        .OrderByDescending(h => h.Tarih)
                        .ToList();

                    dgvKasa.DataSource = hareketler;

                    decimal toplam = hareketler.Sum(h => h.Tutar);
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kasa hareketleri yüklenirken hata oluştu:\n" + ex.Message);
            }
        }


        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            KasaListele();
            TarihFiltrele();
        }

        private void TarihFiltrele()
        {
            DateTime baslangic = dtBaslangic.Value.Date;
            DateTime bitis = dtBitis.Value.Date.AddDays(1);

            using var db = new LokantaDbContext();

            var toplamGelir = db.KasaHareketleri
                .Where(k => k.Tur == "Gelir" && k.Tarih >= baslangic && k.Tarih < bitis)
                .Sum(k => (decimal?)k.Tutar) ?? 0;

            var toplamGider = db.KasaHareketleri
                .Where(k => k.Tur == "Gider" && k.Tarih >= baslangic && k.Tarih < bitis)
                .Sum(k => (decimal?)k.Tutar) ?? 0;

            var netBakiye = toplamGelir - toplamGider;

            lblGelir.Text = $"Gelir: {toplamGelir:N2} ₺";
            lblGider.Text = $"Gider: {toplamGider:N2} ₺";
            lblNetBakiye.Text = $"Net Bakiye: {netBakiye:N2} ₺";
        }







        private void KasaForm_Load(object sender, EventArgs e)
        {
            cmbTur.Items.AddRange(new[] { "Hepsi", "Gelir", "Gider" });
            cmbTur.SelectedIndex = 0;

            cmbEkleTur.Items.AddRange(new[] { "Gelir", "Gider" });
            cmbEkleTur.SelectedIndex = 0;

            dtBaslangic.Value = DateTime.Today.AddDays(-7);
            dtBitis.Value = DateTime.Today;
            dgvKasa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKasa.MultiSelect = false;


            KasaListele();
           
        }

        

        private void KasaListele()
        {
            using (var db = new LokantaDbContext())
            {
                var bas = dtBaslangic.Value.Date;
                var bit = dtBitis.Value.Date.AddDays(1);

                var hareketler = db.KasaHareketleri
                    .Where(k => k.Tarih >= bas && k.Tarih < bit);

                if (cmbTur.SelectedItem.ToString() != "Hepsi")
                    hareketler = hareketler.Where(k => k.Tur == cmbTur.SelectedItem.ToString());

                dgvKasa.DataSource = hareketler
                    .OrderByDescending(k => k.Tarih)
                    .Select(k => new
                    {
                        k.Tarih,
                        k.Aciklama,
                        k.Tutar,
                        k.Tur
                    }).ToList();
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                MessageBox.Show("Açıklama boş olamaz.");
                return;
            }

            if (nudTutar.Value <= 0)
            {
                MessageBox.Show("Tutar 0'dan büyük olmalıdır.");
                return;
            }

            string tur = cmbEkleTur.SelectedItem?.ToString();
            if (tur != "Gelir" && tur != "Gider")
            {
                MessageBox.Show("Lütfen geçerli bir tür seçin.");
                return;
            }

            try
            {
                using (var db = new LokantaDbContext())
                {
                    var yeni = new KasaHareket
                    {
                        Tarih = dtEkleTarih.Value.Date, // <-- Burada değişiklik yapıldı
                        Aciklama = txtAciklama.Text.Trim(),
                        Tutar = nudTutar.Value,
                        Tur = tur
                    };

                    db.KasaHareketleri.Add(yeni);
                    db.SaveChanges();
                }

                MessageBox.Show("Kasa hareketi başarıyla eklendi.");
                txtAciklama.Clear();
                nudTutar.Value = 0;
                dtEkleTarih.Value = DateTime.Now; // (isteğe bağlı)

                KasaListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }


        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKasa.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir işlem seçin.");
                return;
            }

            var seciliSatir = dgvKasa.SelectedRows[0];
            var tarih = seciliSatir.Cells["Tarih"].Value.ToString();
            var aciklama = seciliSatir.Cells["Aciklama"].Value.ToString();

            var onay = MessageBox.Show($"Bu işlemi silmek istediğinize emin misiniz?\n{tarih} - {aciklama}",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes) return;

            try
            {
                using (var db = new LokantaDbContext())
                {
                    DateTime t = Convert.ToDateTime(seciliSatir.Cells["Tarih"].Value);
                    string a = seciliSatir.Cells["Aciklama"].Value.ToString();
                    decimal tutar = Convert.ToDecimal(seciliSatir.Cells["Tutar"].Value);
                    string tur = seciliSatir.Cells["Tur"].Value.ToString();

                    var hareket = db.KasaHareketleri.FirstOrDefault(x =>
                        x.Tarih == t && x.Aciklama == a && x.Tutar == tutar && x.Tur == tur);

                    if (hareket != null)
                    {
                        db.KasaHareketleri.Remove(hareket);
                        db.SaveChanges();
                        MessageBox.Show("Kayıt silindi.");
                    }
                    else
                    {
                        MessageBox.Show("Kayıt bulunamadı.");
                    }
                }

                KasaListele();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n" + ex.Message);
            }
        }

        private void dgvKasa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKasa.Rows[e.RowIndex];

            txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString();
            nudTutar.Value = Convert.ToDecimal(row.Cells["Tutar"].Value);
            cmbEkleTur.SelectedItem = row.Cells["Tur"].Value?.ToString();
        }

    }
}
