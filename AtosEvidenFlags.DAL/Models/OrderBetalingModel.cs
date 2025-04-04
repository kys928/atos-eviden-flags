using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.DAL.Models
{
    public class OrderBetalingModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BetalingId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Betaling { get; set; }
    }
}
