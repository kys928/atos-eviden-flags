using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class ArtikelsubgroepModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ArtikelsubgroepId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Omschrijving { get; set; }

        [Required]
        public int Sorteervolgorde { get; set; }

        public ICollection<ArtikelModel> ArtikelModel { get; set; }
    }
}
