using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IPrijsopgaveBedrukteVlaggenRegelsService
    {
        public Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetAllRows();
    }
}
