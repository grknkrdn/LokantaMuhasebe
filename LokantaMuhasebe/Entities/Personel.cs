using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LokantaMuhasebe.Entities
{
    public class Personel
    {
        public int PersonelID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string? Aciklama { get; set; } // null geçilebilir
        public decimal Maas { get; set; }
        public string Telefon { get; set; }
        public string? Email { get; set; }
        


    }

}
