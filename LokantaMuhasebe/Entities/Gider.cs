using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LokantaMuhasebe.Entities
{
    public class Gider
    {
        public int GiderID { get; set; }
        public string Baslik { get; set; }          // Örn: Et Alımı, Maaş Ödemesi
        public string Aciklama { get; set; }        // Detaylı açıklama
        public decimal Tutar { get; set; }
        public DateTime Tarih { get; set; }
        public string Kategori { get; set; }        // Örn: Personel, Tedarik, Diğer
    }

}
