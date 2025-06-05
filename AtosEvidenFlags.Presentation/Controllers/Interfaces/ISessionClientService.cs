using AtosEvidenFlags.BLL.DTO;

public interface ISessionClientService
{
    Task<KlantDTO> GetClientFromSessionAsync(HttpContext httpContext);
    bool IsUserAdmin(HttpContext httpContext);
}
