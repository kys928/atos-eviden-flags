using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HerinneringModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HerinneringId { get; private set; }

        //TODO foreign key references klant
        [Required]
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

        //TODO foreign key references werknemers
        [Required]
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
    }
}
