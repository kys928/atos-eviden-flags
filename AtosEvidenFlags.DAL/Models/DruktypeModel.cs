using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class DruktypeModel
    {
        [Key]
        public required int TypeId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Type { get; set; }

        [Required]
        [MaxLength(50)]
        public required string TypeCode { get; set; }

        [Required]
        public required decimal Marge { get; set; }

        [Required]
        public required decimal Korting { get; set; }

        [Required]
        [ForeignKey("LeverancierModel")]
        public required int LeverancierId { get; set; }

        public LeverancierModel Leverancier { get; set; }
    }
}
