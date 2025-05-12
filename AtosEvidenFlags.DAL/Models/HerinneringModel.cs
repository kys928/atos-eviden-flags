using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class HerinneringModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HerinneringId { get; private set; }

        [Required]
        [ForeignKey("KlantModel")]
        public int KlantId { get; private set; }

        [Required]
        [MaxLength(50)]
        public string BriefTerAttentieVan { get; private set; }

        [Required]
        public DateTime Herinneringdatum { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Onderwerp { get; private set; }

        [Required]
        public string HerinneringText { get; private set; }

        [Required]
        [ForeignKey("WerknemersModel")]
        public int WerknemerId { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurAdres { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurWoonplaats { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurPostcode { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FactuurNaam { get; private set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; private set; }
        public ICollection<HerinneringFactuurModel> HerinneringFactuur { get; set; }
        public KlantModel Klant { get; set; }
        public WerknemersModel Werknemer { get; set; }
    }
}
