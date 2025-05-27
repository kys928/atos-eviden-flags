using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBevestigingModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BevestigingId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Bevestiging { get; set; } = string.Empty;
    }
}
