using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LokantaMuhasebe.Entities
{
    public class Siparis
    {
        public int SiparisID { get; set; }
        public int MasaId { get; set; }
        public DateTime SiparisTarihi { get; set; }
        public bool Odendi { get; set; } // ✅ EKLENMESİ GEREKEN ÖZELLİK
        public Masa Masa { get; set; } // <-- Bunu ekleyin

        public ICollection<SiparisDetay> SiparisDetaylari { get; set; }



    }
}
