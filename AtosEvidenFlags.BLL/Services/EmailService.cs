using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text.RegularExpressions;

namespace AtosEvidenFlags.BLL.Services
{
    public class EmailService: IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public Task SendEmailAsync(string to, string subject, string body) =>
            SendEmailAsync(to, subject, body, new EmailAttachmentDto[0]);


        public async Task SendEmailAsync(string toEmail, string subject, string body, IEnumerable<EmailAttachmentDto> attachments)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = body,
                TextBody = Regex.Replace(body, "<.*?>", string.Empty)
            };
            foreach (var file in attachments)
            {
                builder.Attachments.Add(
                    file.FileName,
                    file.Content,
                    ContentType.Parse(file.ContentType)
                );
            }

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _settings.SmtpServer,
                _settings.Port,
                SecureSocketOptions.StartTls
            );
            await smtp.AuthenticateAsync(_settings.Username, _settings.Password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}
