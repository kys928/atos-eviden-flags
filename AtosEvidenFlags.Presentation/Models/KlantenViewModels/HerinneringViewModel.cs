using AtosEvidenFlags.BLL.DTO;

namespace AtosEvidenFlags.Presentation.Models
{
    public class HerrineringViewModel
    {
        public List<HerinneringDTO> AllReminders { get; set; } = new List<HerinneringDTO>();
        public HerinneringDTO NewReminder { get; set; } = new HerinneringDTO();
        public int MaxId { get; set; } = new int();
    }
}
