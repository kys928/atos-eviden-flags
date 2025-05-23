using AtosEvidenFlags.BLL.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace AtosEvidenFlags.Presentation.Models
{
	public class HerrineringViewModel
	{
		public List<HerinneringDTO> AllReminders { get; set; } = new List<HerinneringDTO>();
		public HerinneringDTO NewReminder { get; set; } = new HerinneringDTO();
		public List<WerknemersDTO> AllEmployees { get; set; } = new List<WerknemersDTO>();

		public List<SelectListItem> OnderwerpOptions { get; set; } = new List<SelectListItem>();

		public List<SelectListItem> AfgehandeldOptions { get; set; } = new List<SelectListItem>();
	}
}
