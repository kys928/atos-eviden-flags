using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class LeveringDTO
    {
        public int? LeveringId { get; set; }
        public string Levering { get; set; }

        public LeveringDTO() { }

        public LeveringDTO(LeveringModel x)
        {
            LeveringId = x.LeveringId;
            Levering = x.Levering;
        }
    }
}
