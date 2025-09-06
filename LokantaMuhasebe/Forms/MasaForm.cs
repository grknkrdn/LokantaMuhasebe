using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;
using LokantaMuhasebe.Entities;

namespace LokantaMuhasebe.Forms
{
    public partial class MasaForm : Form
    {
        private LokantaDbContext _db = new LokantaDbContext();
        private int _seciliMasaId = 0;

        public MasaForm()
        {
            InitializeComponent();
            MasalariYukle();
        }

        private void MasalariYukle()
        {
            using (var db = new LokantaDbContext())
            {
                dgvMasalar.DataSource = db.Masalar
                    .Select(m => new
                    {
                        m.MasaId,
                        m.MasaAdi,
                        m.Kapasite,
                        m.Durum
                    }).ToList();
            }

            dgvMasalar.Columns["MasaId"].Visible = false;
            


        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMasaAdi.Text))
            {
                MessageBox.Show("Masa adı boş olamaz.");
                return;
            }

            var yeniMasa = new Masa
            {
                MasaAdi = txtMasaAdi.Text,
                Kapasite = (int)nudKapasite.Value,
                Durum = chkDurum.Checked
            };

            using (var db = new LokantaDbContext())
            {
                db.Masalar.Add(yeniMasa);
                db.SaveChanges();
            }

            Temizle();
            MasalariYukle();
        }


        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMasalar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek masayı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMasaAdi.Text))
            {
                MessageBox.Show("Masa adı boş olamaz.");
                return;
            }

            int masaId = (int)dgvMasalar.CurrentRow.Cells["MasaId"].Value;

            using (var db = new LokantaDbContext())
            {
                var masa = db.Masalar.Find(masaId);
                if (masa == null)
                {
                    MessageBox.Show("Seçilen masa bulunamadı.");
                    return;
                }

                masa.MasaAdi = txtMasaAdi.Text;
                masa.Kapasite = (int)nudKapasite.Value;
                masa.Durum = chkDurum.Checked;

                db.SaveChanges();
            }

            MasalariListele();

            MessageBox.Show("Masa başarıyla güncellendi.");
        }


        private void dgvMasalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMasalar.Rows.Count > 0)
            {
                var row = dgvMasalar.Rows[e.RowIndex];

                // Bu değerler kutucuklara gelsin:
                txtMasaAdi.Text = row.Cells["MasaAdi"].Value?.ToString() ?? "";
                nudKapasite.Value = Convert.ToDecimal(row.Cells["Kapasite"].Value ?? 1);
                chkDurum.Checked = Convert.ToBoolean(row.Cells["Durum"].Value ?? false);

                // ID'yi sakla — silme ve güncelleme bu sayede çalışır
                _seciliMasaId = Convert.ToInt32(row.Cells["MasaId"].Value);
            }
        }







        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvMasalar.CurrentRow == null)
                return;

            int masaId = (int)dgvMasalar.CurrentRow.Cells["MasaId"].Value;

            using (var db = new LokantaDbContext())
            {
                var silinecek = db.Masalar.Find(masaId);

                if (silinecek == null)
                {
                    MessageBox.Show("Silinecek masa bulunamadı.");
                    return;
                }

                // Sipariş varsa uyar
                if (db.Siparisler.Any(s => s.MasaId == masaId))
                {
                    MessageBox.Show("Bu masaya ait sipariş var, silinemez.");
                    return;
                }

                db.Masalar.Remove(silinecek);
                db.SaveChanges();
            }

            MasalariListele(); // tabloyu yenile
        }



        private void Temizle()
        {
            txtMasaAdi.Clear();
            nudKapasite.Value = 1;
            chkDurum.Checked = false;
            _seciliMasaId = 0;
        }
        private void MasaForm_Load(object sender, EventArgs e)
        {
            MasalariYukle();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close(); // AnaForm zaten arkada açık
        }
        private void MasalariListele()
        {
            using (var db = new LokantaDbContext())
            {
                dgvMasalar.DataSource = db.Masalar
                    .Select(m => new
                    {
                        m.MasaId,
                        m.MasaAdi,
                        m.Kapasite,
                        m.Durum
                    }).ToList();
            }
            dgvMasalar.Columns["MasaId"].Visible = false;
            dgvMasalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            

        }


        private void nudKapasite_ValueChanged(object sender, EventArgs e)
        {

        }

        
    }

}
