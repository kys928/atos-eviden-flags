using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models
{
    public class HerrineringViewModel
    {
        public List<HerinneringDTO> AllReminders { get; set; } = new List<HerinneringDTO>();
        public HerinneringDTO NewReminder { get; set; } = new HerinneringDTO();
        public int MaxId { get; set; } = new int();
        public List<FactuurDTO> AllFactuurs { get; set; } = new List<FactuurDTO>();
        public List<HerinneringFactuurDTO> AllHerinneringFactuur { get; set; } =
            new List<HerinneringFactuurDTO>();
        public List<int> SelectedFactuurIds { get; set; } = new List<int>();
		public List<WerknemersDTO> AllWerkenemrs { get; set; } = new List<WerknemersDTO>();
	}
}
