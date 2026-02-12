using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Cont
    {
        [Key] public int IDCont { get; set; }
        public int IDClient { get; set; }
        public string IBAN { get; set; }
        public string TipCont { get; set; }
        public double Sold { get; set; }
        public DateTime DataDeschiderii { get; set; }
        public DateTime DataInchideriiCont { get; set; }
        public string Moneda { get; set; }
    }
}
