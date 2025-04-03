using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class VlagformaatModel
    {
        [Key]
        public required int FormaatId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Formaat { get; set; }
    }
}
