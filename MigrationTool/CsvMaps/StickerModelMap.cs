using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class StickerModelMap : ClassMap<StickerModel>
{
    public StickerModelMap()
    {
        Map(m => m.StickerId).Name("StickerId");
        Map(m => m.Sticker).Name("Sticker");
    }
}
