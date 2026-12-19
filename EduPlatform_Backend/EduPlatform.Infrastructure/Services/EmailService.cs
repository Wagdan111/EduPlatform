using EduPlatform.Application.Interfaces.Services;
using EduPlatform.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using MailKit;

namespace EduPlatform.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }


         public async Task SendEmailAsync(
         string to,
         string subject,
         string body)
         {
            // 1. Create email message
            var email = new MimeMessage();

            // 2. Set sender
            email.From.Add(new MailboxAddress(
                "EduPlatform",
                _emailSettings.Email
            ));

            // 3. Set recipient
            email.To.Add(MailboxAddress.Parse(to));

            // 4. Set subject
            email.Subject = subject;

            // 5. Set email body
            email.Body = new TextPart("plain")
            {
                Text = body
            };

            // 6. Connect to Gmail and send email
            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _emailSettings.Host,
                _emailSettings.Port,
                MailKit.Security.SecureSocketOptions.StartTls
            );

            // 7. Authenticate with Gmail
            await smtp.AuthenticateAsync(
                _emailSettings.Email,
                _emailSettings.Password
            );

            // 8. Send email
            await smtp.SendAsync(email);

            // 9. Disconnect
            await smtp.DisconnectAsync(true);
        }
    }
}
