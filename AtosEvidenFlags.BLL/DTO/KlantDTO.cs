using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO;

public class KlantDTO
{
    public int? KlantId { get; set; }

    [Required(ErrorMessage = "Required")]
    public string Naam { get; set; }

    [Required(ErrorMessage = "Required")]
    public string Adres { get; set; }

    [Required(ErrorMessage = "Required")]
    public string Woonplaats { get; set; }

    [Required(ErrorMessage = "Required")]
    public string Postcode { get; set; }

    [Required(ErrorMessage = "Required")]
    public string Telefoon { get; set; }
    public string Fax { get; set; } = string.Empty;

    [Required(ErrorMessage = "Required")]
    public string EmailAdres { get; set; }

    [Required(ErrorMessage = "Required")]
    public string Contactpersoon { get; set; }

    [Required(ErrorMessage = "Required")]
    public string BTWnummer { get; set; }
    public string Notities { get; set; } = string.Empty;
    public int? Debiteurnummer { get; set; } = null;

    [Required(ErrorMessage = "Required")]
    public string FactuurNaam { get; set; }

    [Required(ErrorMessage = "Required")]
    public string FactuurAdres { get; set; }

    [Required(ErrorMessage = "Required")]
    public string FactuurWoonplaats { get; set; }

    [Required(ErrorMessage = "Required")]
    public string FactuurPostcode { get; set; }

    [Required(ErrorMessage = "Required")]
    public string FactuurContactpersoon { get; set; }
    public string NotitiesContactpersoon { get; set; }
    public string GevondenIn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Required")]
    public string FactuurEmail { get; set; }
    public string Geblokkeerd { get; set; } = string.Empty;

    public KlantDTO() { }

    public KlantDTO(KlantModel x)
    {
        KlantId = x.KlantId;
        Naam = x.Naam;
        Adres = x.Adres;
        Woonplaats = x.Woonplaats;
        Postcode = x.Postcode;
        Telefoon = x.Telefoon;
        Fax = x.Fax;
        EmailAdres = x.EmailAdres;
        Contactpersoon = x.Contactpersoon;
        BTWnummer = x.BTWnummer;
        Notities = x.Notities;
        Debiteurnummer = x.Debiteurnummer;
        FactuurNaam = x.FactuurNaam;
        FactuurAdres = x.FactuurAdres;
        FactuurWoonplaats = x.FactuurWoonplaats;
        FactuurPostcode = x.FactuurPostcode;
        FactuurContactpersoon = x.FactuurContactpersoon;
        NotitiesContactpersoon = x.NotitiesContactpersoon;
        GevondenIn = x.GevondenIn;
        FactuurEmail = x.FactuurEmail;
        Geblokkeerd = x.Geblokkeerd;
    }
}
