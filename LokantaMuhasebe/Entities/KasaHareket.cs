using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LokantaMuhasebe.Entities
{
    public class KasaHareket
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        public decimal Tutar { get; set; }
        public string Tur { get; set; } // "Gider"
        public string? Kategori { get; set; } // örn: "Maas"
    }


}