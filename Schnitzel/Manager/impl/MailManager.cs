using System.Text;
using System.Text.Encodings.Web;
using System.Web;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using Schnitzel.Data.Model;
using Schnitzel.Manager.Model;

namespace Schnitzel.Manager.impl;

public class MailManager : IMailManager
{
    private readonly string _senderName;
    private readonly string _senderEmail;
    private readonly string _emailPassword;
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly bool _authentication;
    private readonly string _emailUsername;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MailManager(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _senderName = configuration["Mail:SenderName"];
        _senderEmail = configuration["Mail:SenderEmail"];
        _emailPassword = configuration["Mail:EmailPassword"];
        _smtpHost = configuration["Mail:SmtpHost"];
        _smtpPort = Convert.ToInt32(configuration["Mail:SmtpPort"]);
        _authentication = Convert.ToBoolean(configuration["Mail:Authentication"]);
        _emailUsername = configuration["Mail:EmailUsername"];
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task SendMail(EmailModel emailModel)
    {
        MimeMessage mimeMessage = new MimeMessage();
        Console.WriteLine(_senderName);
        Console.WriteLine(_senderEmail);
        mimeMessage.From.Add(new MailboxAddress(_senderName, _senderEmail));
        mimeMessage.Bcc.AddRange(emailModel.Recipients.Select(x => new MailboxAddress(x.Name, x.Email)));
        mimeMessage.Subject = emailModel.Subject;
        mimeMessage.Body = new TextPart(TextFormat.Html)
        {
            Text = emailModel.Body
        };

        using var client = new SmtpClient();
        await client.ConnectAsync(_smtpHost, _smtpPort);

        // if required do authenticate using username and password
        if (_authentication) await client.AuthenticateAsync(_emailUsername, _emailPassword);

        await client.SendAsync(mimeMessage);
        await client.DisconnectAsync(true);
        client.Dispose();
    }

    public async Task SendEmailConfirmationMail(ApplicationUser user, string token)
    {
        var serverUri = _httpContextAccessor.HttpContext?.Request.GetUri().ToString() ?? "unknown";

        var displayName = DisplayName(user);
        var callbackUrl = serverUri + "confirm-email/" + user.Id + "/" + UrlEncoder.Default.Encode(token);

        StringBuilder builder = new StringBuilder();
        builder.Append("Hallo " + displayName + "!");
        builder.Append("<br><br>");
        builder.Append("Bitte bestätige deinen neuen Account durch klicken auf ");
        builder.Append("<a href=\"" + callbackUrl + "\"> diesen Link</a>.");
        builder.Append("<br><br>");
        builder.Append("Diese Email wurde automatisch erstellt, bitte nicht antworten!");


        EmailModel emailModel = new EmailModel(user.FirstName + " " + user.LastName, user.Email,
            "[Ersti-Tutorium] Neuer Account", builder.ToString());

        await SendMail(emailModel);
    }

    public async Task SendPasswordResetMail(ApplicationUser user, string token)
    {
        var serverUri = _httpContextAccessor.HttpContext?.Request.GetUri().ToString() ?? "unknown";
        var displayName = DisplayName(user);
        var callbackUrl = serverUri + "reset-password/" + user.Id + "/" + UrlEncoder.Default.Encode(token);

        StringBuilder builder = new StringBuilder();
        builder.Append("Hallo " + displayName + "!");
        builder.Append("<br><br>");
        builder.Append("<a href=\"" + callbackUrl + "\">Klicke hier</a> um dein Kennwort zu ändern.");
        builder.Append("<br><br>");
        builder.Append("Ignoriere diese Email, wenn du dein Kennwort nicht ändern willst.<br>");
        builder.Append("Diese Email wurde automatisch erstellt, bitte nicht antworten!");


        EmailModel emailModel = new EmailModel(user.FirstName + " " + user.LastName, user.Email,
            "[Ersti-Tutorium] Kennwort ändern", builder.ToString());

        await SendMail(emailModel);
    }

    public async Task SendFeedbackMail(string feedback, ApplicationUser user)
    {
        var encodedFeedback = HttpUtility.HtmlEncode(feedback).Replace("\n", "<br/>");
        var displayName = DisplayName(user) + " (" + user.Subject.Name + ")";

        var content = $@"
<h1>New Feedback submitted by {displayName}</h1>
<blockquote>
 <p>{encodedFeedback}</p>
</blockquote>
";
        var emailModel = new EmailModel(_senderName, _senderEmail, "New Feedback Received", content);
        await SendMail(emailModel);
    }

    private static string DisplayName(ApplicationUser user) =>
        HttpUtility.HtmlEncode(user.FirstName + " " + user.LastName);
}