using AtosEvidenFlags.BLL.DTO;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AtosEvidenFlags.Presentation.Models;

public class FlagMastOffersViewModel
{
    [ValidateNever]
    public KlantDTO Client { get; set; } = new KlantDTO();
    public List<PrijsopgaveVlaggenEnMastenDTO> FlagMastOffers { get; set; } =
        new List<PrijsopgaveVlaggenEnMastenDTO>();
    public PrijsopgaveVlaggenEnMastenDTO NewOffer { get; set; } =
        new PrijsopgaveVlaggenEnMastenDTO();
    public int? MaxId { get; set; } = null;
    public PrijsopgaveVlaggenEnMastenDTO SelectedOffer { get; set; } =
        new PrijsopgaveVlaggenEnMastenDTO();

    public List<PrijsopgaveVlaggenEnMastenRegelsDTO> InsideLines { get; set; } =
        new List<PrijsopgaveVlaggenEnMastenRegelsDTO>();

    public PrijsopgaveVlaggenEnMastenRegelsDTO NewLine { get; set; } = new();
    public PrijsopgaveVlaggenEnMastenDTO CurrentOffer { get; set; } =
        new PrijsopgaveVlaggenEnMastenDTO();
}
