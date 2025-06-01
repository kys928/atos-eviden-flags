using AtosEvidenFlags.DAL.Models;
using CsvHelper.Configuration;

public class OrderBedrukteVlaggenModelMap : ClassMap<OrderBedrukteVlaggenModel>
{
    public OrderBedrukteVlaggenModelMap()
    {
        Map(m => m.OrderId).Name("OrderId");
        Map(m => m.Ordernummer).Name("Ordernummer");
        Map(m => m.Orderdatum).Name("Orderdatum");
        Map(m => m.Afleverdatum).Name("Afleverdatum");
        Map(m => m.Produktiedatum).Name("Produktiedatum");
        Map(m => m.KlantId).Name("KlantId");
        Map(m => m.LeverancierId).Name("LeverancierId");
        Map(m => m.NaamVlag).Name("NaamVlag");
        Map(m => m.Materiaal).Name("Materiaal");
        Map(m => m.Referentie).Name("Referentie");
        Map(m => m.Afwerking).Name("Afwerking");
        Map(m => m.Betaling).Name("Betaling");
        Map(m => m.Referentie).Name("Referentie");
        Map(m => m.Bevestiging).Name("Bevestiging");
        Map(m => m.Verpakking).Name("Verpakking");
        Map(m => m.Beeldmateriaal).Name("Beeldmateriaal");
        Map(m => m.PrijsopgaveId).Name("PrijsopgaveId");
        Map(m => m.HerhaalOrderId).Name("HerhaalOrderId");
        Map(m => m.Notities).Name("Notities");
        Map(m => m.NotitiesInkoop).Name("Notities inkoop");
        Map(m => m.Bijzonderheden).Name("Bijzonderheden");
        Map(m => m.Geprint).Name("Geprint");
        Map(m => m.ProduktieKlaar).Name("Produktie klaar");
        Map(m => m.Afgeleverd).Name("Afgeleverd");
        Map(m => m.Gefactureerd).Name("Gefactureerd");
        Map(m => m.WerknemerId).Name("WerknemerId");
        Map(m => m.LokatieVlag).Name("LokatieVlag");
        Map(m => m.Label).Name("Label");
        Map(m => m.Levering).Name("Levering");
        Map(m => m.Sticker).Name("Sticker");
        Map(m => m.EmailAdres).Name("E-mail adres");
        Map(m => m.Contactpersoon).Name("Contactpersoon");
    }
}
