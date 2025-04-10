using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class VlagformaatDTO
    {
        public required int FormaatId { get; set; }
        public required string Formaat { get; set; }

        public VlagformaatDTO() { }
        public VlagformaatDTO(VlagformaatModel x) {
            FormaatId = x.FormaatId;
            Formaat = x.Formaat;
        }
    }
}
