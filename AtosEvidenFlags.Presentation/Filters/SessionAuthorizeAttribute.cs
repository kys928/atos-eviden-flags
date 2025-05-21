using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AtosEvidenFlags.Presentation.Filters;
public class SessionAuthorizeAttribute : Attribute, IAuthorizationFilter
{
	public void OnAuthorization(AuthorizationFilterContext context)
	{
		var session = context.HttpContext.Session;

		if (string.IsNullOrEmpty(session.GetString("UserId")))
		{
			var path = context.HttpContext.Request.Path.Value.ToLower();

			if (path.Contains("/account/login") || path.Contains("/css") || path.Contains("/js") || path.Contains("/img"))
			{
				return;
			}

			context.Result = new RedirectToActionResult("Login", "Account", null);
		}
	}
}