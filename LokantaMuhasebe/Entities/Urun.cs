using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace LokantaMuhasebe.Entities
{
    public class Urun
    {
        public int UrunID { get; set; }
        public string UrunAdi { get; set; }
        public decimal BirimFiyat { get; set; }

        [JsonIgnore]
        public virtual ICollection<SiparisDetay> SiparisDetaylari { get; set; }
    }
}
