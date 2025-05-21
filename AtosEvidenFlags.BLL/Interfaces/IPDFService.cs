using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Services
{
    public interface IPDFService
    {
        byte[] PrijsopgaveVlaggenEnMastenToPDF(
            KlantDTO klant,
            PrijsopgaveVlaggenEnMastenDTO prijsopgave,
            List<ArtikelDTO> artikelen
        );
    }
}
