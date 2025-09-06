using System;
using System.Windows.Forms;

namespace LokantaMuhasebe.Forms
{
    public partial class AnaForm : Form
    {
        private string _aktifKullanici;
        private string _aktifRol;

        // Sadece parametreli constructor bırakıldı
        public AnaForm(string kullaniciAdi, string rol)
        {
            InitializeComponent();
            _aktifKullanici = kullaniciAdi;
            _aktifRol = rol;
            this.Load += new System.EventHandler(this.AnaForm_Load);



        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            lblKullanici.Text = $"👤 {_aktifKullanici} ({_aktifRol})";
            lblTarih.Text = $"📅 Tarih: {DateTime.Today:dd.MM.yyyy}";
            timerSaat.Start();

            switch (_aktifRol)
            {
                case "Admin":
                    // Her şeye erişim
                    break;
                case "Operator":
                    btnKullanici.Visible = false;
                    btnYedekleme.Visible = false;
                    break;
            }
        }

        private void timerSaat_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = $"🕓 Saat: {DateTime.Now.ToLongTimeString()}";
        }

        private void btnMasa_Click(object sender, EventArgs e)
        {
            var masa = new MasaForm();
            masa.ShowDialog();
        }

        private void btnSiparis_Click(object sender, EventArgs e)
        {
            var form = new SiparisForm();
            form.ShowDialog();
        }

        private void btnUrun_Click(object sender, EventArgs e)
        {
            var urunForm = new UrunForm(_aktifKullanici, _aktifRol);
            urunForm.ShowDialog();
        }

        private void btnKasa_Click(object sender, EventArgs e)
        {
            var kasa = new KasaForm();
            kasa.ShowDialog();
        }

        private void btnGunSonu_Click(object sender, EventArgs e)
        {
            var rapor = new GunSonuForm();
            rapor.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnKullanici_Click(object sender, EventArgs e)
        {
            var kf = new KullaniciForm(_aktifKullanici, _aktifRol);
            kf.ShowDialog();
        }

        private void btnGiderler_Click(object sender, EventArgs e)
        {
            var frm = new GiderForm();
            frm.ShowDialog();
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            var form = new PersonelForm();
            form.ShowDialog();
        }

        private void btnGelirler_Click(object sender, EventArgs e)
        {
            var form = new GelirForm();
            form.ShowDialog();
        }

        private void btnGrafik_Click(object sender, EventArgs e)
        {
            var form = new CiroGrafikForm();
            form.ShowDialog();
        }

        private void btnYedekleme_Click(object sender, EventArgs e)
        {
            var form = new VeritabanıYedekleForm();
            form.ShowDialog();
        }
    }
}
