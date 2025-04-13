using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;

public interface IClientManager
{
    KlantModel GetClientById(int clientId);
}
