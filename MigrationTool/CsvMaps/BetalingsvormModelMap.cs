using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class BetalingsvormModelMap : ClassMap<BetalingsvormModel>
{
    public BetalingsvormModelMap()
    {
        Map(m => m.BetalingsvormId).Name("BetalingsvormId");
        Map(m => m.Betalingsvorm).Name("Betalingsvorm");
    }
}
