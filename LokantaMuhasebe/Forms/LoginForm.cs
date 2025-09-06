using System;
using System.Linq;
using System.Windows.Forms;
using LokantaMuhasebe.Data;

namespace LokantaMuhasebe.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new LokantaDbContext())
                {
                    var kullanici = db.Kullanicilar
                        .FirstOrDefault(k => k.KullaniciAdi == txtKullanici.Text && k.Sifre == txtSifre.Text);

                    if (kullanici != null)
                    {
                        

                        this.Hide();
                        // Kullanıcı adı ve rol ile AnaForm'u aç
                        var anaForm = new AnaForm(kullanici.KullaniciAdi, kullanici.Rol);
                        anaForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı.");
                    }
                }
            }
            catch (Exception ex)
            {
                string hata = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Giriş sırasında hata oluştu:\n" + hata, "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
