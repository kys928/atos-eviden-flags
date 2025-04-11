using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;

public interface IClientManager
{
    KlantDTO GetClientById(int clientId);
}
