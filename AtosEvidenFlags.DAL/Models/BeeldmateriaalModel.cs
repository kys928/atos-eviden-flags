using System.ComponentModel.DataAnnotations;

namespace AtosEvidenFlags.DAL.Models
{
    public class BeeldmateriaalModel
    {
        [Key]
        public required int BeeldmateriaalId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Beeldmateriaal { get; set; }
    }
}
