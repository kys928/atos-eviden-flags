using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.BLL.DTO
{
    public class KiezenIIDTO
    {
        public string Kiezen { get; set; }

        public KiezenIIDTO() { }

        public KiezenIIDTO(KiezenIIModel x)
        {
            Kiezen = x.Kiezen;
        }
    }
}
