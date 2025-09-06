using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LokantaMuhasebe.Entities
{


    public class SiparisDetay
    {
        public int SiparisDetayID { get; set; } // Birincil anahtar
        public int SiparisID { get; set; }
        public int UrunID { get; set; }
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public Siparis Siparis { get; set; }
        public Urun Urun { get; set; }
        public Masa Masa { get; set; }
        public int MasaId { get; set; }
        

    }





}
