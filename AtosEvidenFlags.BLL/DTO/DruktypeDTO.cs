using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class DruktypeDTO
    {
        public required int TypeId { get; set; }
        public required string Type { get; set; }
        public required string TypeCode { get; set; }
        public required decimal Marge { get; set; }
        public required decimal Korting { get; set; }
        public required int LeverancierId { get; set; }

        public DruktypeDTO() { }

        public DruktypeDTO(DruktypeModel x) {
            TypeId = x.TypeId;
            Type = x.Type;
            TypeCode = x.TypeCode;
            Marge = x.Marge;
            Korting = x.Korting;
            LeverancierId = x.LeverancierId;
        }
    }
}
