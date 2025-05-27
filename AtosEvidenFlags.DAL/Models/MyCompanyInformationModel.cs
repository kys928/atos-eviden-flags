using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
    public class MyCompanyInformationModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? SetupId { get; set; } = null;

        public double? SalesTaxRate { get; set; } = 0.0;

        [MaxLength(50)]
        public string? CompanyName { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Address { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? City { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? StateOrProvince { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? PostalCode { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Country { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? PhoneNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? FaxNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? EmailAdres { get; set; } = string.Empty;

        public string? DefaultInvoiceDescription { get; set; } = string.Empty;

        public int? Factuurnummer { get; set; } = 0;

        public int? KassaBonnummer { get; set; } = 0;
    }
}
