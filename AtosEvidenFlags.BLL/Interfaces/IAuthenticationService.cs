using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
	public interface IAuthenticationService
	{
		WerknemersDTO Authenticate(int werknemerId, string password);
	}
}
