using AtosEvidenFlags.BLL.DTO;

public class SessionClientService : ISessionClientService
{
    private readonly IKlantenService _clientService;

    public SessionClientService(IKlantenService clientService)
    {
        _clientService = clientService;
    }

    public async Task<KlantDTO> GetClientFromSessionAsync(HttpContext httpContext)
    {
        string clientIdStr = httpContext.Session.GetString("ClientId");

        if (int.TryParse(clientIdStr, out int clientId))
        {
            return await _clientService.GetClientAsync(clientId);
        }

        return null;
    }

    public bool IsUserAdmin(HttpContext httpContext)
    {
        var isAdminString = httpContext.Session.GetString("IsAdmin");
        return bool.TryParse(isAdminString, out bool isAdmin) && isAdmin;
    }
}
