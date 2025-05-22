using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public interface IPDFService
    {
        byte[] PrijsopgaveVlaggenEnMastenToPDF(
            KlantModel klant,
            PrijsopgaveVlaggenEnMastenModel prijsopgave,
            List<PrijsopgaveVlaggenEnMastenRegelsModel> artikelen
        );

        byte[] PrijsopgaveBedrukteVlaggenToPDF(
            KlantModel klant,
            PrijsopgaveBedrukteVlaggenModel prijsopgave,
            List<PrijsopgaveBedrukteVlaggenRegelsModel> regels
        );

        List<byte[]> OrderVlaggenEnMastenToPDF(
            KlantModel klant,
            OrderVlaggenEnMastenModel order,
            List<OrderVlaggenEnMastenRegelsModel> regels
        );

        List<byte[]> OrderBedrukteVlaggenToPDF(
            KlantModel klant,
            OrderBedrukteVlaggenModel order,
            List<OrderBedrukteVlaggenRegelsModel> regels
        );

        byte[] HuurContractToPDF(KlantModel klant,
            HuurcontractModel contract,
            List<HuurcontractRegelsModel> regels
        );

        byte[] FactuurToPDF(
            KlantModel klant,
            FactuurModel factuur,
            List<FactuurRegelsModel> regels
        );

        byte[] HerinneringToPDF(
            KlantModel klant,
            HerinneringModel herinnering
        );

    }
}
