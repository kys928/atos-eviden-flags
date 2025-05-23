using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class TransactieModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TransactieId { get; set; }

        [Required]
        public DateTime TransactieDatum { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TransactieBedrag { get; set; }

        [MaxLength(50)]
        public string? Kassabonnummer { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Beschrijving { get; set; } = string.Empty;

        public int? BetalingsvormId { get; set; }

        public int? OrderIdVlaggenenMasten { get; set; }

        public int? OrderIdBedrukteVlaggen { get; set; }

        public int? FactuurId { get; set; }

        public int? HuurcontractId { get; set; }

        public int? WinkelVerkoopId { get; set; }

        public int? WerknemerId { get; set; }

        [Column(TypeName = "TINYINT(1)")]
        public bool? Verwerkt { get; set; }
    }
}
