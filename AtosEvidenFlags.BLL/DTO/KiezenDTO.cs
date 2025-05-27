using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class KiezenDTO
    {
        public string Kiezen { get; set; }

        public KiezenDTO() { }

        public KiezenDTO(KiezenModel x)
        {
            Kiezen = x.Kiezen;
        }
    }
}
