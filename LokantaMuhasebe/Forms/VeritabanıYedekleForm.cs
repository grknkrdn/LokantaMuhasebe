using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LokantaMuhasebe.Forms
{
    public partial class VeritabanıYedekleForm : Form
    {
        // Bağlantı dizesini kendi sunucunuza göre ayarlayın
        private readonly string connectionString = "Server=.;Database=master;Trusted_Connection=True;Connect Timeout=120;";
        public VeritabanıYedekleForm()
        {
            InitializeComponent();
           
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "SQL Server Backup (*.bak)|*.bak";
                sfd.Title = "Yedekleme Dosyasını Seçin";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    txtBackupPath.Text = sfd.FileName;
                }
            }
        }

        private void BtnBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBackupPath.Text))
            {
                MessageBox.Show("Lütfen yedekleme dosya yolunu seçin.");
                return;
            }

            string backupQuery = $"BACKUP DATABASE [LokantaDB] TO DISK = N'{txtBackupPath.Text}' WITH INIT, STATS = 10";
            try
            {
                using (var conn = new SqlConnection("Server=.;Database=LokantaDB;Trusted_Connection=True;"))
                using (var cmd = new SqlCommand($"BACKUP DATABASE [LokantaDB] TO DISK = N'{txtBackupPath.Text}' WITH INIT, STATS = 10", conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Yedekleme başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yedekleme sırasında hata oluştu:\n" + ex.Message);
            }
        }

        private void BtnRestoreBrowse_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "SQL Server Backup (*.bak)|*.bak";
                ofd.Title = "Geri Yüklenecek Yedek Dosyasını Seçin";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtRestorePath.Text = ofd.FileName;
                }
            }
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            SqlConnection.ClearAllPools();

            if (string.IsNullOrWhiteSpace(txtRestorePath.Text))
            {
                MessageBox.Show("Lütfen geri yüklenecek dosya yolunu seçin.");
                return;
            }

            string dbName = "LokantaDB";
            string restoreScript = $@"
            ALTER DATABASE [{dbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            RESTORE DATABASE [{dbName}] FROM DISK = N'{txtRestorePath.Text}' WITH REPLACE;
            ALTER DATABASE [{dbName}] SET MULTI_USER;
            ";


            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(restoreScript, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Geri yükleme başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Geri yükleme sırasında hata oluştu:\n" + ex.ToString());
            }
        }



        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
