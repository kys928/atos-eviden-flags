using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class KeizenModel
    {
        [Key]
        [Required]
        [MaxLength(50)]
        public string Keizen { get; set; }
    }
}
