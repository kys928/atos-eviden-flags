using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models;

public class ArtikelModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int? ArtikelId { get; set; } = 0;

    [ForeignKey("ArtikelgroepModel")]
    public int? ArtikelGroep { get; set; } = 0;

    [ForeignKey("ArtikelsubgroepModel")]
    public int? ArtikelSubgroep { get; set; } = 0;

    [Key]
    [MaxLength(50)]
    public string? Artikelnummer { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Omschrijving { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? OmschrijvingLang { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? OmschrijvingVoorKoppeling { get; set; } = string.Empty;

    public int? FormaatId { get; set; } = 0;

    public int? MastId { get; set; } = 0;

    [DataType(DataType.Currency)]
    public decimal? Prijs { get; set; } = 0.0m;

    [DataType(DataType.Currency)]
    public decimal? Actieprijs { get; set; } = 0.0m;

    [DataType(DataType.Currency)]
    public decimal? Inkoopprijs { get; set; } = 0.0m;

    [MaxLength(50)]
    public string? VoorraadArtikel { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Afbeelding { get; set; } = string.Empty;

    public int? Aantal { get; set; } = 0;

    [DataType(DataType.DateTime)]
    public DateTime? ActieVan { get; set; } = DateTime.MinValue;

    [DataType(DataType.DateTime)]
    public DateTime? ActieTot { get; set; } = DateTime.MinValue;

    [MaxLength(50)]
    public string? Verzendkosten { get; set; } = string.Empty;

    [DataType(DataType.DateTime)]
    public DateTime? DatumWijziging { get; set; } = DateTime.UtcNow;
}
