using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Filiala
    {
        [Key] public int IDFiliala { get; set; }
        public string Denumire { get; set; }
        public int IDAdresa { get; set; }
        [ForeignKey("IDAdresa")]
        public Adresa AdresaFiliala { get; set; }
        public string NrTelefon { get; set; }
        public string Email { get; set; }
        public string IBAN { get; set; }
    }
}
