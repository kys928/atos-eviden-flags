using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class LeverancierDTO
    {
        public int? LeverancierId { get; set; }
        public string Naam { get; set; }
        public string Adres { get; set; }
        public string Woonplaats { get; set; }
        public string Postcode { get; set; }
        public string Telefoon { get; set; }
        public string Fax { get; set; }
        public string EmailAdres { get; set; }
        public string Contactpersoon { get; set; }
        public string Notities { get; set; }

        public LeverancierDTO() { }

        public LeverancierDTO(LeverancierModel x)
        {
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
