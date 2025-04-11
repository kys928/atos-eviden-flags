/* using AtosEvidenFlags.BLL.Interfaces; */
/* using AtosEvidenFlags.DAL.Models; */
/* using AtosEvidenFlags.DAL.Repositories.Interfaces; */
/* using Microsoft.AspNetCore.Identity; */

/* namespace AtosEvidenFlags.BLL.Implementations */
/* { */
/* 	public class AuthenticationService : IAuthenticationService */
/* 	{ */
/* 		private readonly IClientRepository _clientRepository; */
/* 		private readonly IPasswordHasher<WerknemersModel> _passwordHasher; */

/* 		public AuthenticationService(IClientRepository clientRepository, IPasswordHasher<WerknemersModel> passwordHasher) */
/* 		{ */
/* 			_clientRepository = clientRepository; */
/* 			_passwordHasher = passwordHasher; */
/* 		} */

/* 		public WerknemersDTO Authenticate(int werknemerId, string password) */
/* 		{ */
/* 			var user = _clientRepository.GetById(werknemerId); */

/* 			if (user != null) */
/* 			{ */
/* 				var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password); */

/* 				if (result == PasswordVerificationResult.Success) */
/* 				{ */
/* 					return new WerknemersDTO */
/* 					{ */
/* 						WerknemerId = user.WerknemerId, */
/* 						Werknemer = user.Werknemer, */
/* 						Admin = user.Admin */
/* 					}; */
/* 				} */
/* 			} */
/* 			return null; */
/* 		} */
/* 	} */
/* } */

// 				if (result == PasswordVerificationResult.Success)
// 				{
// 					return new WerknemersDTO
// 					{
// 						WerknemerId = user.WerknemerId,
// 						Werknemer = user.Werknemer,
// 						Admin = user.Admin
// 					};
// 				}
// 			}
// 			return null;
// 		}
// 	}
// }
