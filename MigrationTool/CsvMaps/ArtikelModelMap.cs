using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class ArtikelModelMap : ClassMap<ArtikelModel>
{
    public ArtikelModelMap()
    {
        Map(m => m.ArtikelGroep).Name("Artikel groep");
        Map(m => m.ArtikelSubgroep).Name("Artikelsubgroep");
        Map(m => m.Artikelnummer).Name("Artikelnummer");
        Map(m => m.Omschrijving).Name("Omschrijving");
        Map(m => m.OmschrijvingLang).Name("Omschrijving lang");
        Map(m => m.OmschrijvingVoorKoppeling).Name("Omschrijving voor koppeling");
        Map(m => m.FormaatId).Name("formaatId");
        Map(m => m.MastId).Name("mastId");
        Map(m => m.Prijs).Name("Prijs");
        Map(m => m.Actieprijs).Name("Actieprijs");
        Map(m => m.Inkoopprijs).Name("inkoopprijs");
        Map(m => m.VoorraadArtikel).Name("VoorraadArtikel");
        Map(m => m.Afbeelding).Name("Afbeelding");
        Map(m => m.Aantal).Name("Aantal");
        Map(m => m.ActieVan).Name("Actievan");
        Map(m => m.ActieTot).Name("Actietot");
        Map(m => m.Verzendkosten).Name("Verzendkosten");
        Map(m => m.DatumWijziging).Name("DatumWijziging");
    }
}
