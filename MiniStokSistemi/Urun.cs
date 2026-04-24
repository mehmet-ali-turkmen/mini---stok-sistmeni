using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStokSistemi
{
    public class Urun
    {
        public string UrunAdi {  get; set; }

        public decimal Fiyat {  get; set; }

        public int Stok {  get; set; }

        public int ID { get; set; }

        List<Urun> Urunlist = new List<Urun>();

    }
}
