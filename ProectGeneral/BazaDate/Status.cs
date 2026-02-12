using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectGeneral.BazaDate
{
    public class Status
    {
        [Key] public int IDStatus { get; set; }
        public int IDCredit { get; set; }
        public string StatusCredit { get; set; }
        public DateTime Data { get; set; }
    }
}
