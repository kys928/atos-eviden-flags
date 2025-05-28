using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.Services
{
    public class PrijsopgaveBedrukteVlaggenRegelsService : IPrijsopgaveBedrukteVlaggenRegelsService
    {
        private readonly IPrijsopgaveBedrukteVlaggenRegelsRepo _prijsregels;
        public PrijsopgaveBedrukteVlaggenRegelsService(IPrijsopgaveBedrukteVlaggenRegelsRepo hello) {
            _prijsregels = hello;
        }

        public async Task<List<PrijsopgaveBedrukteVlaggenRegelsDTO>> GetAllRows() {
            List<PrijsopgaveBedrukteVlaggenRegelsDTO> rs = new();
            foreach (PrijsopgaveBedrukteVlaggenRegelsModel x in await _prijsregels.GetAllRows()) {
                rs.Add(new PrijsopgaveBedrukteVlaggenRegelsDTO(x));
            }
            return rs;
        }
    }
}
