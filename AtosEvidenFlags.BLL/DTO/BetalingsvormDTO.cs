using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class BetalingsvormDTO
    {
        public required int? BetalingsvormId { get; set; }
        public required string Betalingsvorm { get; set; }

        public BetalingsvormDTO() { }

        public BetalingsvormDTO(BetalingsvormModel x)
        {
            BetalingsvormId = x.BetalingsvormId;
            Betalingsvorm = x.Betalingsvorm;
        }
    }
}
