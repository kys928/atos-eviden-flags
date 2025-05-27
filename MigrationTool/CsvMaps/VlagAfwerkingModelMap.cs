using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class VlagAfwerkingModelMap : ClassMap<VlagAfwerkingModel>
{
    public VlagAfwerkingModelMap()
    {
        Map(m => m.AfwerkingId).Name("AfwerkingId");
        Map(m => m.Afwerking).Name("Afwerking");
    }
}
