using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderVlaggenMastService : IOrderVlaggenMastService
    {
        private readonly IOrderVlaggenMastRepo _ordervlaggenenmastenrepo;

        public OrderVlaggenMastService(IOrderVlaggenMastRepo x)
        {
            _ordervlaggenenmastenrepo = x;
        }

        public async Task<IEnumerable<OrderVlaggenEnMastenDTO>> GetAllClientOrders(int ClientId)
        {
            List<OrderVlaggenEnMastenDTO> returner = new();
            IEnumerable<OrderVlaggenEnMastenModel> hello =
                await _ordervlaggenenmastenrepo.GetAllClientOrders(ClientId);
            foreach (OrderVlaggenEnMastenModel x in hello)
            {
                OrderVlaggenEnMastenDTO newDTO = new OrderVlaggenEnMastenDTO(x);
                returner.Add(newDTO);
            }
            return returner;
        }

        public async Task<OrderVlaggenEnMastenDTO> CreateFlagMastOrderAsync(OrderVlaggenEnMastenDTO dto)
        {
            var model = new OrderVlaggenEnMastenModel
            {
                Ordernummer = dto.Ordernummer,
                Orderdatum = dto.Orderdatum,
                Afleverdatum = dto.Afleverdatum,
                KlantId = dto.KlantId,
                Betaling = dto.Betaling,
                Bevestiging = dto.Bevestiging,
                PrijsopgaveId = dto.PrijsopgaveId,
                BTW = dto.BTW,
                Bijzonderheden = dto.Bijzonderheden,
                Notities = dto.Notities,
                Geprint = dto.Geprint,
                Afgeleverd = dto.Afgeleverd,
                Gefactureerd = dto.Gefactureerd,
                AfleverAdres = dto.AfleverAdres,
                AfleverWoonplaats = dto.AfleverWoonplaats,
                AfleverPostcode = dto.AfleverPostcode,
                AfleverContactpersoon = dto.AfleverContactpersoon,
                AfleverTelefoon = dto.AfleverTelefoon,
                AfleverNaam = dto.AfleverNaam,
                WerknemerId = dto.WerknemerId,
                EmailAdres = dto.EmailAdres,
                Contactpersoon = dto.Contactpersoon
            };

            await _ordervlaggenenmastenrepo.AddOrderAsync(model);
            return new OrderVlaggenEnMastenDTO(model);
        }

        public async Task<OrderVlaggenEnMastenDTO> GetOrderById(int orderId)
        {
            var model = await _ordervlaggenenmastenrepo.GetOrderAsync(orderId);
            if (model == null) throw new KeyNotFoundException($"Order {orderId} not found.");

            return new OrderVlaggenEnMastenDTO(model);
        }

        public async Task<List<OrderVlaggenEnMastenRegelsDTO>> GetOrderBedrukteVlaggenRows(int orderId)
        {
            var rows = await _ordervlaggenenmastenrepo.GetOrderBedrukteVlaggenRowsAsync(orderId);
            return rows
                .Select(r => new OrderVlaggenEnMastenRegelsDTO(r))
                .ToList();
        }
    }
}

