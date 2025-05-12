using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces
{
    public interface IAuthManager
    {
        List<WerknemersModel> GetAll();
        Task<WerknemersModel?> GetWerknemerById(int werknemerId);
        WerknemersModel? GetWerknemerByName(string name);
    }
}
