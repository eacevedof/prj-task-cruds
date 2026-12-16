using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using TaskCSharp.Core.Infrastructure.Global;

namespace TaskCSharp.Modules.Mailer.Infrastructure.Mail;

/// <summary>
/// SMTP mailer implementation (MailKit).
/// Mirrors PHP: FuncMailer
/// </summary>
public sealed class SmtpMailer : IMailer
{
    private readonly GlobalState _global;

    public SmtpMailer(GlobalState global) => _global = global;

    public async Task SendAsync(string to, string subject, string body, bool isHtml = false)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_global.MailFrom));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart(isHtml ? "html" : "plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(_global.MailSmtpHost, _global.MailSmtpPort, MailKit.Security.SecureSocketOptions.None);

        if (!string.IsNullOrEmpty(_global.MailSmtpUser))
        {
            await client.AuthenticateAsync(_global.MailSmtpUser, _global.MailSmtpPass);
        }

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}