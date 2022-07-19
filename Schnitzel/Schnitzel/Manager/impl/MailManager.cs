using System.Text;
using System.Text.Encodings.Web;
using DSCP;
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
        mimeMessage.From.Add(new MailboxAddress(_senderName, _senderEmail));
        mimeMessage.To.Add(new MailboxAddress(emailModel.RecipientName, emailModel.RecipientEmail));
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
        
        var displayName = user.FirstName + " " + user.LastName;
        var callbackUrl =  serverUri + "confirm-email/" + user.Id + "/" + UrlEncoder.Default.Encode(token);

        StringBuilder builder = new StringBuilder();
        builder.Append("Dear " + displayName + "!");
        builder.Append("<br><br>");
        builder.Append("Please confirm your account by clicking this link: ");
        builder.Append("<a href=\"" + callbackUrl + "\">" + callbackUrl + "</a>");
        builder.Append("<br><br>");
        builder.Append("Please do not answer to this email!");


        EmailModel emailModel = new EmailModel(user.FirstName + " " + user.LastName, user.Email,
            "Confirm your email address", builder.ToString());

        await SendMail(emailModel);
    }

    public async Task SendPasswordResetMail(ApplicationUser user, string token)
    {
        var serverUri = _httpContextAccessor.HttpContext?.Request.GetUri().ToString() ?? "unknown";
        var displayName = user.FirstName + " " + user.LastName;
        var callbackUrl = serverUri + "password-reset/" + user.Id + "/" + UrlEncoder.Default.Encode(token);

        StringBuilder builder = new StringBuilder();
        builder.Append("Dear " + displayName + "!");
        builder.Append("<br><br>");
        builder.Append("Please visit this link to reset your password ");
        builder.Append("<a href=\"" + callbackUrl + "\">" + callbackUrl + "</a>");
        builder.Append("<br><br>");
        builder.Append("Ignore this email, if you do not intend to reset your password.");


        EmailModel emailModel = new EmailModel(user.FirstName + " " + user.LastName, user.Email,
            "Confirm your email address", builder.ToString());

        await SendMail(emailModel);
    }

    public async Task SendFeedbackMail(string feedback, ApplicationUser? user)
    {
        var encodedFeedback = System.Web.HttpUtility.HtmlEncode(feedback).Replace("\n", "<br/>");
        var username = user == null ? "an anonymous user" : $"{user.FirstName} {user.LastName} ({user.UserName})";

        var content = $@"
<h1>New Feedback submitted by {username}</h1>
<blockquote>
 <p>{encodedFeedback}</p>
</blockquote>
";
        var emailModel = new EmailModel(_senderName, _senderEmail, "New Feedback Received", content);

        await SendMail(emailModel);
    }
}