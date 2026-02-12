using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Tranzactie
    {
        [Key] public int IDTranzactie { get; set; }
        public int IDContSursa { get; set; }
        public int IDClientDest { get; set; }
        public decimal Suma { get; set; }
        public DateTime DataTranzactiei { get; set; }
        public string TipTranzactie { get; set; }
        public string Descriere { get; set; }
        public string Moneda { get; set; }
    }
}
