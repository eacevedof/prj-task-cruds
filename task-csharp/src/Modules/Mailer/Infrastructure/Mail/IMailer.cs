using System.Threading.Tasks;

namespace TaskCSharp.Modules.Mailer.Infrastructure.Mail;

/// <summary>
/// Mailer interface.
/// Mirrors PHP: MailerInterface
/// </summary>
public interface IMailer
{
    Task SendAsync(string to, string subject, string body, bool isHtml = false);
}