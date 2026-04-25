using AuthenticationService.Application.Interfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService.Infrastructure.Authentication
{
    public class EmailService(IOptions<EmailSettings> settings) : IEmailService
    {
        private readonly EmailSettings _settings = settings.Value;

        public async Task SendResetPasswordEmailAsync(string to, string resetLink)
        {
            using var smtpClient = new SmtpClient(_settings.SmtpServer)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = "Сброс пароля",
                Body = $@"
                    <h3>Сброс пароля</h3>
                    <p>Пожалуйста, перейдите по следующей ссылке, чтобы установить новый пароль:</p>
                    <a href='{resetLink}'>{resetLink}</a>
                    <p>Если вы не запрашивали сброс, просто проигнорируйте это письмо.</p>",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(to);

            await smtpClient.SendMailAsync(mailMessage);
        }

        public async Task SendConfirmEmailAsync(string to, string confirmLink)
        {
            using var smtpClient = new SmtpClient(_settings.SmtpServer)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = "Регистрация",
                Body = $@"
                    <h3>Регистрация</h3>
                    <p>Пожалуйста, перейдите по следующей ссылке, чтобы подтвердить адрес электронной почты:</p>
                    <a href='{confirmLink}'>{confirmLink}</a>
                    <p>Если вы не запрашивали регистрацию, просто проигнорируйте это письмо.</p>",
                IsBodyHtml = true,
            };

            mailMessage.To.Add(to);

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
