using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class KiezenModel
    {
        [Key]
        [Required]
        [MaxLength(50)]
        public string Kiezen { get; set; }
    }
}
