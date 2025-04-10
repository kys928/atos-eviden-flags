using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class BetalingsvormDTO
    {
        public required int BetalingsvormId { get; set; }
        public required string Betalingsvorm { get; set; }

        public BetalingsvormDTO() { }

        public BetalingsvormDTO(BetalingsvormModel x) {
            BetalingsvormId = x.BetalingsvormId;
            Betalingsvorm = x.Betalingsvorm;
        }
    }
}
