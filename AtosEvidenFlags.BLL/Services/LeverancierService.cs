using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class LeverancierService : ILeverancierService
    {
        private readonly ILeverancierRepo _leverancierRepo;

        public LeverancierService(ILeverancierRepo leverancierRepo)
        {
            _leverancierRepo = leverancierRepo;
        }

        public async Task<LeverancierDTO> GetSpecificLeverancier(int leverancierId)
        {
            var leverancier = await _leverancierRepo.GetSpecificLeverancier(leverancierId);
            return leverancier == null ? null : new LeverancierDTO(leverancier);
        }

        public async Task<List<LeverancierDTO>> GetAllLeveranciers()
        {
            List<LeverancierDTO> res = new();
            foreach (LeverancierModel x in await _leverancierRepo.GetAllLeveranciers())
            {
                res.Add(new LeverancierDTO(x));
            }
            return res;
        }
    }
}
