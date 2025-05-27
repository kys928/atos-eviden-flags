using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models;

public class KlantenViewModel
{
    public KlantDTO Client { get; set; } = new KlantDTO();
    public bool IsEditing { get; set; } = false;
    public List<KlantDTO> AllClients { get; set; }

    // By default this is false, but when it's creating a new client, it becomes true
    public bool IsCreatingNewClient { get; set; } = false;
}
