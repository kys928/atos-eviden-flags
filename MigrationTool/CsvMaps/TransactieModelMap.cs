using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class TransactieModelMap : ClassMap<TransactieModel>
{
    public TransactieModelMap()
    {
        Map(m => m.TransactieId).Name("TransactieId");
        Map(m => m.TransactieDatum).Name("TransactieDatum");
        Map(m => m.TransactieBedrag).Name("TransactieBedrag");
        Map(m => m.Kassabonnummer).Name("Kassabonnummer");
        Map(m => m.Beschrijving).Name("Beschrijving");
        Map(m => m.BetalingsvormId).Name("BetalingsvormId");
        Map(m => m.OrderIdVlaggenenMasten).Name("OrderIdVlaggenenMasten");
        Map(m => m.OrderIdBedrukteVlaggen).Name("OrderIdBedrukteVlaggen");
        Map(m => m.FactuurId).Name("FactuurId");
        Map(m => m.HuurcontractId).Name("HuurcontractId");
        Map(m => m.WinkelVerkoopId).Name("WinkelVerkoopId");
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.Verwerkt).Name("Verwerkt");
    }
}
