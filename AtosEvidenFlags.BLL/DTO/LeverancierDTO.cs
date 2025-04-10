using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class LeverancierDTO
    {
        public required int LeverancierId { get; set; }
        public required string Naam { get; set; }
        public required string Adres { get; set; }
        public required string Woonplaats { get; set; }
        public required string Postcode { get; set; }
        public required string Telefoon { get; set; }
        public required string Fax { get; set; }
        public required string EmailAdres { get; set; }
        public required string Contactpersoon { get; set; }
        public required string Notities { get; set; }

        public LeverancierDTO() { }
        public LeverancierDTO(LeverancierModel x) {
            LeverancierId = x.LeverancierId;
            Naam = x.Naam;
            Adres = x.Adres;
            Woonplaats = x.Woonplaats;
            Postcode = x.Postcode;
            Telefoon = x.Telefoon;
            Fax = x.Fax;
            EmailAdres = x.EmailAdres;
            Contactpersoon = x.Contactpersoon;
            Notities = x.Notities;
        }

    }
}
