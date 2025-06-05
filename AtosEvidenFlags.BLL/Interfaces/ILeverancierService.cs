using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface ILeverancierService
    {
        public Task<LeverancierDTO> GetSpecificLeverancier(int leverancierId);

        public Task<List<LeverancierDTO>> GetAllLeveranciers();
    }
}
