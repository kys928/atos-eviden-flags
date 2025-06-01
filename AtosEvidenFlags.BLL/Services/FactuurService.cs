using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services;

public class FactuurService : IFactuurService
{
    private readonly IFactuurRepo _factuurRepo;

    public FactuurService(IFactuurRepo factuurRepo)
    {
        _factuurRepo = factuurRepo;
    }

    public async Task CreateFactuurAsync(FactuurDTO dto)
    {
        var factuur = new FactuurModel
        {
            Factuurnummer = dto.Factuurnummer,
            Order = dto.Order,
            Huurcontract = dto.Huurcontract,
            KlantId = dto.KlantId,
            Factuurdatum = dto.Factuurdatum,
            Vervaldatum = dto.Vervaldatum,
            Betaling = dto.Betaling,
            BTW = dto.BTW,
            Geprint = dto.Geprint,
            DigitaalGeprint = dto.DigitaalGeprint,
            FactuurAdres = dto.FactuurAdres,
            FactuurWoonplaats = dto.FactuurWoonplaats,
            FactuurPostcode = dto.FactuurPostcode,
            FactuurContactpersoon = dto.FactuurContactpersoon,
            FactuurNaam = dto.FactuurNaam,
            FactuurReferentie = dto.FactuurReferentie,
            FactuurText = dto.FactuurText,
            Betaald = dto.Betaald,
            OpenstaandBedrag = dto.OpenstaandBedrag,
            EmailAdres = dto.EmailAdres,
            Contactpersoon = dto.Contactpersoon,
            BTWnummer = dto.BTWnummer,
            Verstuurd = dto.Verstuurd,
        };

        if (!ValidateFields(factuur))
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");

        await _factuurRepo.AddFactuurAsync(factuur);
    }

    public async Task DeleteFactuurAsync(int factuurId)
    {
        await _factuurRepo.DeleteFactuurAsync(factuurId);
    }

    public async Task<FactuurDTO> GetFactuurInfoAsync(int factuurId)
    {
        if (factuurId < 1)
            throw new InvalidOperationException("ID cannot be less than 1");

        var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
        if (factuur == null)
            throw new ArgumentException($"Factuur with ID {factuurId} not found.");

        return new FactuurDTO(factuur);
    }

    public async Task UpdateFactuurAsync(FactuurDTO dto)
    {
        var factuur = await _factuurRepo.GetFactuurByIdAsync(dto.FactuurId.Value);
        if (factuur == null)
            throw new ArgumentException($"Factuur with ID {dto.FactuurId} not found.");

        factuur.Factuurnummer = dto.Factuurnummer;
        factuur.Order = dto.Order;
        factuur.Huurcontract = dto.Huurcontract;
        factuur.KlantId = dto.KlantId;
        factuur.Factuurdatum = dto.Factuurdatum;
        factuur.Vervaldatum = dto.Vervaldatum;
        factuur.Betaling = dto.Betaling;
        factuur.BTW = dto.BTW;
        factuur.Geprint = dto.Geprint;
        factuur.DigitaalGeprint = dto.DigitaalGeprint;
        factuur.FactuurAdres = dto.FactuurAdres;
        factuur.FactuurWoonplaats = dto.FactuurWoonplaats;
        factuur.FactuurPostcode = dto.FactuurPostcode;
        factuur.FactuurContactpersoon = dto.FactuurContactpersoon;
        factuur.FactuurNaam = dto.FactuurNaam;
        factuur.FactuurReferentie = dto.FactuurReferentie;
        factuur.FactuurText = dto.FactuurText;
        factuur.Betaald = dto.Betaald;
        factuur.OpenstaandBedrag = dto.OpenstaandBedrag;
        factuur.EmailAdres = dto.EmailAdres;
        factuur.Contactpersoon = dto.Contactpersoon;
        factuur.BTWnummer = dto.BTWnummer;
        factuur.Verstuurd = dto.Verstuurd;

        if (!ValidateFields(factuur))
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");

        await _factuurRepo.UpdateFactuurAsync(factuur);
    }

    public async Task<decimal> CalculateTotalAmountAsync(int factuurId)
    {
        var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
        if (factuur == null)
            throw new ArgumentException($"Factuur with ID {factuurId} not found.");

        if (factuur.OpenstaandBedrag == null)
            throw new InvalidOperationException("OpenstaandBedrag is not set.");
        decimal totaalExclBtw = factuur.OpenstaandBedrag ?? 0m;
        return totaalExclBtw + (totaalExclBtw * (decimal)(factuur.BTW / 100));
    }

    public async Task<List<FactuurDTO>> GetAllFacturenAsync()
    {
        var facturen = await _factuurRepo.GetAllFacturenAsync();
        return facturen.Select(f => new FactuurDTO(f)).ToList();
    }

    public async Task<List<FactuurDTO>> GetFacturenByKlantIdAsync(int klantId)
    {
        var facturen = await _factuurRepo.GetFacturenByKlantIdAsync(klantId);
        return facturen.Select(f => new FactuurDTO(f)).ToList();
    }

    public async Task MarkFactuurAsPaidAsync(int factuurId)
    {
        var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
        if (factuur == null)
            throw new ArgumentException($"Factuur with ID {factuurId} not found.");

        factuur.Betaald = true;
        factuur.OpenstaandBedrag = 0;

        await _factuurRepo.UpdateFactuurAsync(factuur);
    }

    public async Task SendInvoiceEmailAsync(int factuurId, string recipientEmail)
    {
        var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
        if (factuur == null)
            throw new ArgumentException($"Factuur with ID {factuurId} not found.");

        // Placeholder for actual email logic
        factuur.Verstuurd = true;
        await _factuurRepo.UpdateFactuurAsync(factuur);
    }

    public async Task<byte[]> GenerateInvoicePdfAsync(int factuurId)
    {
        var factuur = await _factuurRepo.GetFactuurByIdAsync(factuurId);
        if (factuur == null)
            throw new ArgumentException($"Factuur with ID {factuurId} not found.");

        // Placeholder for actual PDF generation
        return Array.Empty<byte>();
    }

    public async Task<IEnumerable<FactuurDTO>> SearchFacturenAsync(string searchTerm)
    {
        var facturen = await _factuurRepo.SearchFacturenAsync(searchTerm);
        return facturen.Select(f => new FactuurDTO(f));
    }

    private bool ValidateFields(object model)
    {
        var properties = model.GetType().GetProperties();
        foreach (var prop in properties)
        {
            var maxLengthAttr =
                prop.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault()
                as MaxLengthAttribute;
            if (maxLengthAttr != null)
            {
                var value = prop.GetValue(model) as string;
                if (!string.IsNullOrEmpty(value) && value.Length > maxLengthAttr.Length)
                    return false;
            }
        }
        return true;
    }

    public async Task<FactuurDTO> GetFactuurByIdAsync(int factuurId)
    {
        var m =
            await _factuurRepo.GetFactuurByIdAsync(factuurId)
            ?? throw new KeyNotFoundException($"Factuur {factuurId} not found");
        return new FactuurDTO(m);
    }

    public async Task<List<FactuurRegelsDTO>> GetFactuurRegelsAsync(int factuurId)
    {
        var rows = await _factuurRepo.GetFactuurRegelsAsync(factuurId);
        return rows.Select(r => new FactuurRegelsDTO(r)).ToList();
    }

    public async Task<int> GetMaxInvoiceIdAsync()
    {
        return await _factuurRepo.GetMaxInvoiceIdAsync();
    }
}
