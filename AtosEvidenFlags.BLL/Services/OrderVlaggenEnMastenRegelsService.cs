using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderVlaggenEnMastenRegelsService : IOrderVlaggenEnMastenRegelsService
    {
        private readonly IOrderVlaggenEnMastenRegelsRepo _repo;

        public OrderVlaggenEnMastenRegelsService(IOrderVlaggenEnMastenRegelsRepo repo)
        {
            _repo = repo;
        }

        public async Task<List<OrderVlaggenEnMastenRegelsDTO>> GetAllRows()
        {
            return (await _repo.GetAllRows())
                .Select(x => new OrderVlaggenEnMastenRegelsDTO(x))
                .ToList();
        }
    }
}
