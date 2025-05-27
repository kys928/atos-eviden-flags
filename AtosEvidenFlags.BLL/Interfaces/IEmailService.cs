using AtosEvidenFlags.BLL.DTO;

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
