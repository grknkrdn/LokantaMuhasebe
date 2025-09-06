using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LokantaMuhasebe.Entities
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }
        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
        public string AdSoyad { get; set; }
        public string Rol { get; set; }  // "Admin" veya "Operator"
        public string Telefon { get; set; }

        public string Email { get; set; } // Opsiyonel
        public DateTime KayitTarihi { get; set; }
    }

}
