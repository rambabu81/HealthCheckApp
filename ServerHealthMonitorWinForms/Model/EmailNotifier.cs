using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using NLog;

namespace ServerHealthMonitorWinForms.Model
{
    public class EmailNotifier
    {
        private static readonly Logger Logger = LogManager.GetCurrentClassLogger();
        private readonly SmtpSettings _smtp;

        public EmailNotifier(SmtpSettings smtp)
        {
            _smtp = smtp;
        }

        public async Task SendAsync(List<string> recipients, string subject, string body)
        {
            if (recipients == null || recipients.Count == 0)
            {
                Logger.Warn("Email skipped because no recipients are configured");
                return;
            }

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_smtp.FromEmail, _smtp.FromDisplayName),
                    Subject = subject,
                    Body = body
                };

                foreach (var email in recipients
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    message.To.Add(email);
                }

                using var client = new SmtpClient(_smtp.Host, _smtp.Port)
                {
                    EnableSsl = _smtp.EnableSsl,
                    Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
                };

                await client.SendMailAsync(message);
                Logger.Info("Email sent successfully. Subject: {0}", subject);
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to send email. Subject: {0}", subject);
                throw;
            }
        }
    }
}