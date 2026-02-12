using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Client
    {
        [Key] public int IDClient { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string CNP { get; set; }
        public DateTime DataNasterii { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public bool EsteActiv { get; set; }
        public string TipCivila { get; set; }
        public int IDAdresa { get; set; }
        public string Parola { get; set; }
    }
}
