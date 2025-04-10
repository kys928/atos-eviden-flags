using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class KiezenIIModel
    {
        [Key]
        [Required]
        [MaxLength(50)]
        public string Kiezen { get; set; }
    }
}
