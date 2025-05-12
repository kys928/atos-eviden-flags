using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
	public interface IAuthenticationService
	{
		Task<WerknemersDTO> AuthenticateAsync(string employeeEmail, string password);
	}
}