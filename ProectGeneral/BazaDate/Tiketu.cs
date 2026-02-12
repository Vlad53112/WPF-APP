using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Tiketu
    {
        [Key] public int IDTiket { get; set; }
        public int IDClient { get; set; }
        public string Titlu { get; set; }
        public string Descriere { get; set; }
        public string Stare { get; set; }
        public DateTime DataDeschiderii { get; set; }
        public DateTime? DataRezolvarii { get; set; }
    }
}
