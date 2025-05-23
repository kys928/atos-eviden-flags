using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class WinkelverkoopModelMap : ClassMap<WinkelverkoopModel>
{
    public WinkelverkoopModelMap()
    {
        Map(m => m.WinkelVerkoopId).Name("WinkelVerkoopId");
        Map(m => m.DatumWinkelverkoop).Name("DatumWinkelverkoop");
        Map(m => m.Kassabonnummer).Name("Kassabonnummer");
        Map(m => m.Referentie).Name("Referentie");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.Naam).Name("Naam");
        Map(m => m.Adres).Name("Adres");
        Map(m => m.Woonplaats).Name("Woonplaats");
        Map(m => m.Postcode).Name("Postcode");
        Map(m => m.Geprint).Name("Geprint");
        Map(m => m.Betalingsvorm).Name("Betalingsvorm");
        Map(m => m.Werknemer).Name("Werknemer");
        Map(m => m.BTW).Name("BTW");
    }
}
