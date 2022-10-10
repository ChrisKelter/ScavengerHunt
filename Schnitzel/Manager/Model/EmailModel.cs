namespace Schnitzel.Manager.Model;

public class EmailModel
{
    public IEnumerable<MailAddress> Recipients;
    public string Subject { get; set; }
    public string Body { get; set; }

    public EmailModel(string recipientName, string recipientEmail, string subject, string body)
    {
        Recipients = new List<MailAddress> { new(recipientName,recipientEmail) };
        Subject = subject;
        Body = body;
    }

    public EmailModel(IEnumerable<MailAddress> recipients, string subject, string body)
    {
        Recipients = recipients;
        Subject = subject;
        Body = body;
    }
}

public record MailAddress(string Email, string Name);