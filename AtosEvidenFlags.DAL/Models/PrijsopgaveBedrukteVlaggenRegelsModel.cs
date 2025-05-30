using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AtosEvidenFlags.DAL.Models
{
	public class PrijsopgaveBedrukteVlaggenRegelsModel
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int PrijsopgaveRegelId { get; set; }


		[ForeignKey("PrijsopgaveBedrukteVlaggenModel")]
		public int? PrijsopgaveId { get; set; }


		[MaxLength(50)]
		public string Formaat { get; set; } = string.Empty;


		[MaxLength(50)]
		public string Type { get; set; } = string.Empty;


		[MaxLength(50)]
		public string? Kleuren { get; set; } = string.Empty;


		public int Hoeveelheid { get; set; }


		public decimal Prijs { get; set; }

		public decimal? Inkoopprijs { get; set; }

		public PrijsopgaveBedrukteVlaggenModel? Prijsopgave { get; set; }
	}
}
