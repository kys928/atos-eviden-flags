using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.DTO
{
    public class EmailAttachmentDto
    {
        public string FileName { get; set; } = default;
        public byte[] Content { get; set; } = default;
        public string ContentType { get; set; } = default;  
    }
}
