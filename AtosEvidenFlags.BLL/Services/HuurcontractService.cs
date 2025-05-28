using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

public class HuurcontractService : IHuurcontractService
{
    private readonly IHuurcontractRepo _huurcontractRepo;

    public HuurcontractService(IHuurcontractRepo huurcontractRepo)
    {
        _huurcontractRepo = huurcontractRepo;
    }

    public async Task<int?> CreateContractAsync(HuurcontractDTO contract)
    {
        if (!ValidateFields(contract))
        {
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");
        }

        var model = new HuurcontractModel
        public async Task<HuurcontractDTO> GetContractById(int contractId)
        {
            KlantId = contract.KlantId,
            HurenVanaf = contract.HurenVanaf,
            HurenTot = contract.HurenTot,
            Orderdatum = contract.Orderdatum,
            Referentie = contract.Referentie,
            Acceptatie = contract.Acceptatie,
            BTW = contract.BTW,
            Betaling = contract.Betaling,
            Bijzonderheden = contract.Bijzonderheden,
            Notities = contract.Notities,
            Geprint = contract.Geprint,
            Afgeleverd = contract.Afgeleverd,
            Gefactureerd = contract.Gefactureerd,
            AfleverAdres = contract.AfleverAdres,
            AfleverWoonplaats = contract.AfleverWoonplaats,
            AfleverPostcode = contract.AfleverPostcode,
            AfleverContactpersoon = contract.AfleverContactpersoon,
            AfleverTelefoon = contract.AfleverTelefoon,
            AfleverNaam = contract.AfleverNaam,
            OfferteInfo = contract.OfferteInfo,
            WerknemerId = contract.WerknemerId,
            EmailAdres = contract.EmailAdres,
            ContactPersoon = contract.ContactPersoon,
        };

        return await _huurcontractRepo.AddContractAsync(model);
    }

    public async Task<HuurcontractDTO> GetContractAsync(int contractId)
    {
        var model = await _huurcontractRepo.GetContractAsync(contractId);
        if (model == null)
        {
            throw new ArgumentException($"Contract with ID {contractId} not found.");
        }

            var model = await _repo.GetContractAsync(contractId)
                        ?? throw new KeyNotFoundException($"Huurcontract {contractId} not found.");
        return new HuurcontractDTO(model);
    }

        public async Task<List<HuurcontractRegelsDTO>> GetContractRegelsAsync(int contractId)
    public async Task<List<HuurcontractDTO>> GetContractsByClientIdAsync(int clientId)
    {
        var models = await _huurcontractRepo.GetContractsByClientIdAsync(clientId);
        return models.Select(m => new HuurcontractDTO(m)).ToList();
    }

    public async Task UpdateContractAsync(HuurcontractDTO contract)
    {
        if (!ValidateFields(contract))
        {
            throw new ArgumentException("One or more fields exceed their maximum allowed length.");
        }

        var existing = await _huurcontractRepo.GetContractAsync(contract.HuurcontractId.Value);
        if (existing == null)
        {
            throw new ArgumentException($"Contract with ID {contract.HuurcontractId} not found.");
        }

        // Update fields
        existing.KlantId = contract.KlantId;
        existing.HurenVanaf = contract.HurenVanaf;
        existing.HurenTot = contract.HurenTot;
        existing.Orderdatum = contract.Orderdatum;
        existing.Referentie = contract.Referentie;
        existing.Acceptatie = contract.Acceptatie;
        existing.BTW = contract.BTW;
        existing.Betaling = contract.Betaling;
        existing.Bijzonderheden = contract.Bijzonderheden;
        existing.Notities = contract.Notities;
        existing.Geprint = contract.Geprint;
        existing.Afgeleverd = contract.Afgeleverd;
        existing.Gefactureerd = contract.Gefactureerd;
        existing.AfleverAdres = contract.AfleverAdres;
        existing.AfleverWoonplaats = contract.AfleverWoonplaats;
        existing.AfleverPostcode = contract.AfleverPostcode;
        existing.AfleverContactpersoon = contract.AfleverContactpersoon;
        existing.AfleverTelefoon = contract.AfleverTelefoon;
        existing.AfleverNaam = contract.AfleverNaam;
        existing.OfferteInfo = contract.OfferteInfo;
        existing.WerknemerId = contract.WerknemerId;
        existing.EmailAdres = contract.EmailAdres;
        existing.ContactPersoon = contract.ContactPersoon;

        await _huurcontractRepo.UpdateContractAsync(existing);
    }

    public async Task DeleteContractAsync(int contractId)
    {
        await _huurcontractRepo.DeleteContractAsync(contractId);
    }

    public async Task<int> GetMaxContractIdAsync()
    {
        return await _huurcontractRepo.GetMaxContractIdAsync();
    }

    private bool ValidateFields(object contract)
    {
        var properties = contract.GetType().GetProperties();
        foreach (var prop in properties)
        {
            var maxLengthAttr =
                prop.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault()
                as MaxLengthAttribute;
            if (maxLengthAttr != null)
            {
                var value = prop.GetValue(contract) as string;
                if (value != null && value.Length > maxLengthAttr.Length)
                {
                    Console.WriteLine(
                        $"Property {prop.Name} exceeds max length of {maxLengthAttr.Length}."
                    );
                    return false;
                }
            }
            var rows = await _repo.GetContractRegelsAsync(contractId);
            return rows
                .Select(r => new HuurcontractRegelsDTO(r))
                .ToList();
        }
        return true;
    }
}
