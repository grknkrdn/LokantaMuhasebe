using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class PersonelForm : Form
    {
        public PersonelForm()
        {
            InitializeComponent();
            Listele();
        }

        private void Listele()
        {
            using var db = new LokantaDbContext();
            var liste = db.Personeller.Select(p => new
            {
                p.PersonelID,
                p.Ad,
                p.Soyad,
                p.Aciklama,
                p.Telefon,
                p.Email,
                p.Maas
            }).ToList();

            dgvPersoneller.DataSource = liste;
            dgvPersoneller.Columns["Aciklama"].HeaderText = "Açıklama";
            dgvPersoneller.Columns["PersonelID"].Visible = false;
            dgvPersoneller.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEmail.Clear();
            nudMaas.Value = 0;
        }

        private bool GirdiKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları boş bırakılamaz.");
                return false;
            }

            if (!Regex.IsMatch(txtAd.Text, @"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s]+$") ||
                !Regex.IsMatch(txtSoyad.Text, @"^[a-zA-ZğüşöçıİĞÜŞÖÇ\s]+$"))
            {
                MessageBox.Show("Ad ve Soyad sadece harf içermelidir.");
                return false;
            }

            if (!Regex.IsMatch(txtTelefon.Text, @"^\d+$"))
            {
                MessageBox.Show("Telefon sadece rakamlardan oluşmalıdır.");
                return false;
            }

            if (nudMaas.Value <= 0)
            {
                MessageBox.Show("Maaş pozitif bir değer olmalıdır.");
                return false;
            }

            return true;
        }


        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirdiKontrol()) return;

            using var db = new LokantaDbContext();

            var personel = new Personel
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text,
                Telefon = txtTelefon.Text,
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text,
                Maas = nudMaas.Value
            };
            if (!txtAd.Text.All(char.IsLetter) || !txtSoyad.Text.All(char.IsLetter))
            {
                MessageBox.Show("Ad ve soyad sadece harf içerebilir.");
                return;
            }
            if (!txtTelefon.Text.All(char.IsDigit))
            {
                MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır.");
                return;
            }




            db.Personeller.Add(personel);
            db.SaveChanges();

            MessageBox.Show("Personel başarıyla eklendi.");
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvPersoneller.CurrentRow == null) return;

            int id = (int)dgvPersoneller.CurrentRow.Cells["PersonelID"].Value;
            using var db = new LokantaDbContext();

            var silinecek = db.Personeller.Find(id);
            if (silinecek == null) return;

            db.Personeller.Remove(silinecek);
            db.SaveChanges();

            MessageBox.Show("Personel silindi.");
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvPersoneller.CurrentRow == null) return;

            int id = (int)dgvPersoneller.CurrentRow.Cells["PersonelID"].Value;
            using var db = new LokantaDbContext();
            var p = db.Personeller.Find(id);
            if (p == null) return;

            if (!GirdiKontrol()) return;

            p.Ad = txtAd.Text;
            p.Soyad = txtSoyad.Text;
            p.Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text;
            p.Telefon = txtTelefon.Text;
            p.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text;
            p.Maas = nudMaas.Value;

            db.SaveChanges();
            MessageBox.Show("Personel güncellendi.");
            Listele();
            Temizle();
        }

        private void btnMaasOde_Click(object sender, EventArgs e)
        {
            if (dgvPersoneller.CurrentRow == null) return;

            int id = (int)dgvPersoneller.CurrentRow.Cells["PersonelID"].Value;
            using var db = new LokantaDbContext();
            var p = db.Personeller.Find(id);
            if (p == null) return;

            var hareket = new KasaHareket
            {
                Tarih = DateTime.Now.Date,
                Aciklama = $"Maaş Ödemesi - {p.Ad} {p.Soyad}",
                Tutar = p.Maas,
                Tur = "Gider",
                Kategori = "Maas"
            };

            db.KasaHareketleri.Add(hareket);

            db.SaveChanges();

            MessageBox.Show("Maaş ödeme kaydı kasaya işlendi.");
        }

        private void dgvPersoneller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvPersoneller.Rows[e.RowIndex];

                txtAd.Text = row.Cells["Ad"].Value?.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value?.ToString();
                txtTelefon.Text = row.Cells["Telefon"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                nudMaas.Text = row.Cells["Maas"].Value?.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString();
            }
        }


        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            this.Close(); // Ana form açık kalacak
        }
    }
}
