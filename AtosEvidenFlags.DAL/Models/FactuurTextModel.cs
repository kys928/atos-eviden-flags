using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class FactuurTextModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
<<<<<<< HEAD
        public int FactuurTextId { get; set; }
=======
        public int FactruurTextId { get; set; }
>>>>>>> 7030a946e9c63212c0f5bfbcd43967936d55426b

        [Required]
        [MaxLength(50)]
        public string FactuurText { get; set; }
    }
}
