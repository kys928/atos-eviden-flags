using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class ArtikelDTO
    {
        public required int ArtikelId { get; set; }
        public required int ArtikelGroep { get; set; }
        public required int ArtikelSubgroep { get; set; }
        public required string Artikelnummer { get; set; }
        public required string Omschrijving { get; set; }
        public required string OmschrijvingLang { get; set; }
        public required string OmschrijvingVoorKoppeling { get; set; }
        public required int FormaatId { get; set; }
        public required int MastId { get; set; }
        public required decimal Prijs { get; set; }
        public required decimal Actieprijs { get; set; }
        public required decimal Inkoopprijs { get; set; }
        public required string VoorraadArtikel { get; set; }
        public required string Afbeelding { get; set; }
        public required int Aantal { get; set; }
        public required DateTime ActieVan { get; set; }
        public required DateTime ActieTot { get; set; }
        public required string Verzendkosten { get; set; }
        public required DateTime DatumWijziging { get; set; }

        public ArtikelDTO() { }

        public ArtikelDTO(ArtikelModel x) {
            ArtikelId = x.ArtikelId;
            ArtikelGroep = x.ArtikelGroep;
            ArtikelSubgroep = x.ArtikelSubgroep;
            Artikelnummer = x.Artikelnummer;
            Omschrijving = x.Omschrijving;
            OmschrijvingLang = x.OmschrijvingLang;
            OmschrijvingVoorKoppeling = x.OmschrijvingVoorKoppeling;
            FormaatId = x.FormaatId;
            MastId = x.MastId;
            Prijs = x.Prijs;
            Actieprijs = x.Actieprijs;
            Inkoopprijs = x.Inkoopprijs;
            VoorraadArtikel = x.VoorraadArtikel;
            Afbeelding = x.Afbeelding;
            Aantal = x.Aantal;
            ActieVan = x.ActieVan;
            ActieTot = x.ActieTot;
            Verzendkosten = x.Verzendkosten;
            DatumWijziging = x.DatumWijziging;
        }
    }
}
