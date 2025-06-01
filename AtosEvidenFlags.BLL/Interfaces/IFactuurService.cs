using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces;

public interface IFactuurService
{
    Task CreateFactuurAsync(FactuurDTO dto);
    Task UpdateFactuurAsync(FactuurDTO dto);
    Task DeleteFactuurAsync(int factuurId);
    Task<decimal> CalculateTotalAmountAsync(int factuurId);
    Task<List<FactuurDTO>> GetAllFacturenAsync();
    Task<List<FactuurDTO>> GetFacturenByKlantIdAsync(int klantId);
    Task MarkFactuurAsPaidAsync(int factuurId);
    Task SendInvoiceEmailAsync(int factuurId, string recipientEmail);
    Task<byte[]> GenerateInvoicePdfAsync(int factuurId);
    Task<IEnumerable<FactuurDTO>> SearchFacturenAsync(string searchTerm);
    Task<FactuurDTO> GetFactuurByIdAsync(int factuurId);
    Task<List<FactuurRegelsDTO>> GetFactuurRegelsAsync(int factuurId);
    Task<int> GetMaxInvoiceIdAsync();
}
