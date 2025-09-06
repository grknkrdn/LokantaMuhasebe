using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class UrunForm : Form
    {

        private string _aktifKullaniciAdi;
        private string _aktifRol;

        public UrunForm(string kullaniciAdi, string rol)
        {
            InitializeComponent();
            _aktifKullaniciAdi = kullaniciAdi;
            _aktifRol = rol;
        }

        private void UrunForm_Load(object sender, EventArgs e)
        {
            UrunleriListele();
        }

        private void UrunleriListele()
        {
            using (var db = new LokantaDbContext())
            {
                dgvUrunler.DataSource = db.Urunler.ToList();
            }

            dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Ürün adı boş bırakılamaz.");
                return;
            }

            if (nudFiyat.Value <= 0)
            {
                MessageBox.Show("Ürün fiyatı 0'dan büyük olmalıdır.");
                return;
            }


            try
            {
                using (var db = new LokantaDbContext())
                {
                    var urun = new Urun
                    {
                        UrunAdi = txtUrunAdi.Text,
                        BirimFiyat = nudFiyat.Value
                    };

                    db.Urunler.Add(urun);
                    db.SaveChanges();
                }

                MessageBox.Show("Ürün başarıyla eklendi.");
                txtUrunAdi.Clear();
                nudFiyat.Value = 0;
                UrunleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA:\n" + ex.Message, "Ürün Ekleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var row = dgvUrunler.Rows[e.RowIndex];

                    txtUrunAdi.Text = row.Cells["UrunAdi"].Value?.ToString();
                    nudFiyat.Value = Convert.ToDecimal(row.Cells["BirimFiyat"].Value ?? 0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satır verisi alınamadı:\n" + ex.Message, "Hücre Tıklama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.");
                return;
            }

            try
            {
                int urunId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["UrunID"].Value);

                using (var db = new LokantaDbContext())
                {
                    var silinecek = db.Urunler.Find(urunId);

                    if (silinecek != null)
                    {
                        db.Urunler.Remove(silinecek);
                        db.SaveChanges();

                        MessageBox.Show("Ürün silindi.");
                        UrunleriListele();
                        txtUrunAdi.Clear();
                        nudFiyat.Value = 0;
                    }
                    else
                    {
                        MessageBox.Show("Ürün veritabanında bulunamadı.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message);
            }
        }


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ürünü seçin.");
                return;
            }

            try
            {
                int urunId = Convert.ToInt32(dgvUrunler.CurrentRow.Cells["UrunID"].Value);

                using (var db = new LokantaDbContext())
                {
                    var urun = db.Urunler.Find(urunId);

                    if (urun != null)
                    {
                        urun.UrunAdi = txtUrunAdi.Text;
                        urun.BirimFiyat = nudFiyat.Value;

                        db.SaveChanges();

                        MessageBox.Show("Ürün güncellendi.");
                        UrunleriListele();
                        txtUrunAdi.Clear();
                        nudFiyat.Value = 0;
                    }
                    else
                    {
                        MessageBox.Show("Ürün veritabanında bulunamadı.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu:\n" + ex.Message);
            }
        }

        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
