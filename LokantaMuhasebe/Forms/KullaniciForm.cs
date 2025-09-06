using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class KullaniciForm : Form
    {
        private string _aktifKullanici;
        private string _aktifRol;

        public KullaniciForm(string aktifKullanici, string aktifRol)
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.KullaniciForm_Load);

            _aktifKullanici = aktifKullanici;
            _aktifRol = aktifRol;
        }

        private void KullaniciForm_Load(object sender, EventArgs e)
        {
            if (_aktifRol != "Admin")
            {
                MessageBox.Show("Bu alana yalnızca Admin erişebilir.");
                this.Close();
                return;
            }
            cmbRol.Items.AddRange(new[] { "Admin", "Operator" });
            cmbRol.SelectedIndex = 0;
            dtKayit.Value = DateTime.Now;
            Listele();
        }

        private void Listele()
        {
            try
            {
                using var db = new LokantaDbContext();
                var liste = db.Kullanicilar.ToList();

                dgvKullanicilar.DataSource = liste;
                dgvKullanicilar.Columns["KullaniciID"].Visible = false;
                dgvKullanicilar.Columns["Sifre"].Visible = false;
                dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvKullanicilar.Refresh();
            }
            catch (Exception ex)
            {
                var detay = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("HATA:\n" + detay, "Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string placeholderAdSoyad = "Ad Soyad";
                string placeholderKullaniciAdi = "Kullanıcı Adı";
                string placeholderSifre = "Şifre (PasswordChar)";
                string placeholderTelefon = "Telefon No";
                string placeholderEmail = "E-Mail";

                if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                    txtKullaniciAdi.Text == placeholderKullaniciAdi ||
                    string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                    txtAdSoyad.Text == placeholderAdSoyad ||
                    string.IsNullOrWhiteSpace(txtSifre.Text) ||
                    txtSifre.Text == placeholderSifre)
                {
                    MessageBox.Show("Lütfen zorunlu alanları geçerli bilgilerle doldurunuz.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("E-Mail alanı boş bırakılamaz.");
                    return;
                }
                if (!txtAdSoyad.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
                {
                    MessageBox.Show("Ad Soyad alanı sadece harf içerebilir.");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtTelefon.Text) && !txtTelefon.Text.All(char.IsDigit))
                {
                    MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır.");
                    return;
                }

                using var db = new LokantaDbContext();

                if (db.Kullanicilar.Any(k => k.KullaniciAdi == txtKullaniciAdi.Text))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten var.");
                    return;
                }

                var yeni = new Kullanici
                {
                    KullaniciAdi = txtKullaniciAdi.Text.Trim(),
                    Sifre = txtSifre.Text.Trim(),
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Rol = cmbRol.SelectedItem.ToString(),
                    Telefon = string.IsNullOrWhiteSpace(txtTelefon.Text) ? "-" : txtTelefon.Text,
                    Email = txtEmail.Text.Trim(),
                    KayitTarihi = dtKayit.Value
                };

                db.Kullanicilar.Add(yeni);
                db.SaveChanges();

                MessageBox.Show("Kullanıcı başarıyla eklendi.");

                Listele();
            }
            catch (Exception ex)
            {
                var detay = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("HATA:\n" + detay, "Uygulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
                return;

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("E-Mail alanı boş bırakılamaz.");
                return;
            }

            int id = (int)dgvKullanicilar.CurrentRow.Cells["KullaniciID"].Value;
            using var db = new LokantaDbContext();
            var k = db.Kullanicilar.Find(id);
            if (k != null)
            {
                k.KullaniciAdi = txtKullaniciAdi.Text.Trim();
                k.AdSoyad = txtAdSoyad.Text;
                k.Sifre = txtSifre.Text;
                k.Rol = cmbRol.SelectedItem.ToString();
                k.Telefon = txtTelefon.Text;
                k.Email = txtEmail.Text.Trim();
                k.KayitTarihi = dtKayit.Value;
                db.SaveChanges();
                Listele();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
                return;

            int id = (int)dgvKullanicilar.CurrentRow.Cells["KullaniciID"].Value;
            string silinecekKullaniciAdi = dgvKullanicilar.CurrentRow.Cells["KullaniciAdi"].Value?.ToString();

            // Mevcut kullanıcı kendini silemesin
            if (string.Equals(silinecekKullaniciAdi, _aktifKullanici, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Kendi hesabınızı silemezsiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var db = new LokantaDbContext();
            var silinecek = db.Kullanicilar.Find(id);
            if (silinecek != null)
            {
                db.Kullanicilar.Remove(silinecek);
                db.SaveChanges();
                Listele();
            }
        }

        

        private void dgvKullanicilar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvKullanicilar.Rows[e.RowIndex];
                txtKullaniciAdi.Text = row.Cells["KullaniciAdi"].Value?.ToString() ?? "";
                txtAdSoyad.Text = row.Cells["AdSoyad"].Value?.ToString() ?? "";
                txtSifre.Text = row.Cells["Sifre"].Value?.ToString() ?? "";
                cmbRol.SelectedItem = row.Cells["Rol"].Value?.ToString() ?? "Operator";
                txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value == null || row.Cells["Email"].Value == DBNull.Value
                    ? ""
                    : row.Cells["Email"].Value.ToString();
                dtKayit.Value = row.Cells["KayitTarihi"].Value != null
                    ? Convert.ToDateTime(row.Cells["KayitTarihi"].Value)
                    : DateTime.Now;
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}