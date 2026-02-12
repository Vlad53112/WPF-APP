using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Card
    {
        [Key] public int IDCard { get; set; }
        public int IDCont { get; set; }
        public string NrCard { get; set; }
        public string ExpirareCard { get; set; }
        public string CVV { get; set; }
        public string TipCard { get; set; }
    }
}
