using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LokantaMuhasebe.Entities
{
    public class Gelir
    {
        public int GelirID { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        public string Kategori { get; set; }
        public decimal Tutar { get; set; }
    }
}
