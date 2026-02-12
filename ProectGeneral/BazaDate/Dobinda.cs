using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Dobinda
    {
        [Key] public int IDDobinda { get; set; }
        public int IDCredit { get; set; }
        public float DobindaValoare { get; set; }
        public DateTime DataModificarii { get; set; }
        public int Perioada { get; set; }
    }
}
