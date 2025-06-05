using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface IPrijsopgaveBedrukteVlaggenRegelsRepo
    {
        public Task<List<PrijsopgaveBedrukteVlaggenRegelsModel>> GetAllRows();
    }
}
