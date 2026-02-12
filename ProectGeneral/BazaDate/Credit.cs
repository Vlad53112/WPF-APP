using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Credit
    {
        [Key] public int IDCredit { get; set; }
        public int IDClient { get; set; }
        public string TipCredit { get; set; }
        public decimal Suma { get; set; }
        public int Perioada { get; set; }
        public DateTime DataAcordarii { get; set; }
    }
}
