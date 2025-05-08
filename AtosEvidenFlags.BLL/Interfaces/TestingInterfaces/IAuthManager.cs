using AtosEvidenFlags.DAL.Models;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces.TestingInterfaces
{
	public interface IAuthManager
	{
		List<WerknemersModel> GetAll();
		Task<WerknemersModel?> GetWerknemerById(int werknemerId);
		WerknemersModel? GetWerknemerByName(string name);
	}
}
