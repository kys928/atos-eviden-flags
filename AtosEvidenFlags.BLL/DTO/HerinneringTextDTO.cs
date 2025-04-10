using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class HerinneringTextDTO
    {
        public int HerinneringTextId { get; set; }
        public string HerinneringText { get; set; }
        public string HerinneringTextBrief { get; set; }

        public HerinneringTextDTO() { }
        public HerinneringTextDTO(HerinneringTextModel x) {
            HerinneringTextId = x.HerinneringTextId;
            HerinneringText = x.HerinneringText;
            HerinneringTextBrief = x.HerinneringTextBrief;
        }
    }
}
