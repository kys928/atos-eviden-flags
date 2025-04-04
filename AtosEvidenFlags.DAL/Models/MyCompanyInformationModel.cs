using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class MyCompanyInformationModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SetupId { get; private set; }

        [Required]
        public double SalesTaxRate { get; private set; }

        [Required]
        [MaxLength(50)]
        public string CompanyName { get; private set; }

        [Required]
        [MaxLength(255)]
        public string Address { get; private set; }

        [Required]
        [MaxLength(50)]
        public string City { get; private set; }

        [Required]
        [MaxLength(50)]
        public string StateOrProvince { get; private set; }

        [Required]
        [MaxLength(50)]
        public string PostalCode { get; private set; }

        [Required]
        [MaxLength(50)]
        public string Country { get; private set; }

        [Required]
        [MaxLength(50)]
        public string PhoneNumber { get; private set; }

        [Required]
        [MaxLength(50)]
        public string FaxNumber { get; private set; }

        [Required]
        [MaxLength(50)]
        public string EmailAdres { get; private set; }

        [Required]
        public string DefaultInvoiceDescription { get; private set; }

        [Required]
        public int Factuurnummer { get; private set; }

        [Required]
        public int KassaBonnummer { get; private set; }
    }
}
