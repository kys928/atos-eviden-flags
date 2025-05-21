using AtosEvidenFlags.BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendEmailAsync(
        string to,
        string subject,
        string body,
        IEnumerable<EmailAttachmentDto> attachments
    );
    }
}
