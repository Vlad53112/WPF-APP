using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Adresa
    {

       [Key] public int IDAdresa { get; set; }
        public string Tara { get; set; }
        public string Oras { get; set; }
        public string Strada { get; set; }
        public string NrBloc { get; set; }
    }
}
