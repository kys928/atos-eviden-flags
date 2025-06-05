using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.DAL.Interfaces
{
    public interface ILeverancierRepo
    {
        public Task<LeverancierModel?> GetSpecificLeverancier(int leverancierId);

        public Task<List<LeverancierModel>> GetAllLeveranciers();
    }
}
