using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HerinneringFactuurDTO
    {
        public int? HerinneringId { get; set; }
        public int? FactuurId { get; set; }
        public decimal? OpenstaandBedrag { get; set; }
        public decimal? FactuurBedrag { get; set; }

        public HerinneringFactuurDTO() { }

        public HerinneringFactuurDTO(HerinneringFactuurModel x)
        {
            HerinneringId = x.HerinneringId;
            FactuurId = x.FactuurId;
            OpenstaandBedrag = x.OpenstaandBedrag;
            FactuurBedrag = x.FactuurBedrag;
        }
    }
}
