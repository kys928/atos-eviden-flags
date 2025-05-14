using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class VlagformaatDTO
    {
        public required int FormaatId { get; set; }
        public required string Formaat { get; set; }

        public VlagformaatDTO() { }

        public VlagformaatDTO(VlagformaatModel x)
        {
            FormaatId = x.FormaatId;
            Formaat = x.Formaat;
        }
    }
}
