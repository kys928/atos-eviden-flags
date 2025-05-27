using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces
{
    public interface IFactuurManager
    {
        FactuurModel GetFactuurById(int factuurId);
        void AddFactuur(FactuurModel factuur);
    }
}
