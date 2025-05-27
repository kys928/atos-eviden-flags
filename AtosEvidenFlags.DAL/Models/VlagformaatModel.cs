using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class VlagformaatModel
    {
        [Key]
        public int FormaatId { get; set; }

        [MaxLength(50)]
        public string Formaat { get; set; } = string.Empty;
    }
}
