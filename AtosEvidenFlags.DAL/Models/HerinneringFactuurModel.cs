using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class HerinneringFactuurModel
    {
        [Required]
        [ForeignKey("HerinneringModel")]
        public int HerinneringId { get; private set; }

        [Required]
        [ForeignKey("FactuurModel")]
        public int FactuurId { get; private set; }

        [Required]
        public decimal OpenstaandBedrag { get; private set; }

        [Required]
        public decimal FactuurBedrag { get; private set; }
    }
}
