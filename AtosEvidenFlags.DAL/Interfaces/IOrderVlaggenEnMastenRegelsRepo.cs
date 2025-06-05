using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IOrderVlaggenEnMastenRegelsRepo
    {
        public Task<List<OrderVlaggenEnMastenRegelsModel>> GetAllRows();
    }
}
