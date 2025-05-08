using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class BeeldmateriaalDTO
    {
        public required int BeeldmateriaalId { get; set; }
        public required string Beeldmateriaal { get; set; }

        public BeeldmateriaalDTO() { }

        public BeeldmateriaalDTO(BeeldmateriaalModel x)
        {
            BeeldmateriaalId = x.BeeldmateriaalId;
            Beeldmateriaal = x.Beeldmateriaal;
        }
    }
}
