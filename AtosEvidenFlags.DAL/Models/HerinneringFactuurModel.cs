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
        //TODO foreign key references herinnering
        [Required]
        public int HerinneringId { get; private set; }

        //TODO foreign key references factuur
        [Required]
        public int FactuurId { get; private set; }

        [Required]
        public decimal OpenstaandBedrag { get; private set; }

        [Required]
        public decimal FactuurBedrag { get; private set; }
    }
}
