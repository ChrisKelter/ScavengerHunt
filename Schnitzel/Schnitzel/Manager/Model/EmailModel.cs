namespace Schnitzel.Manager.Model;

public class EmailModel
{
    public string RecipientEmail { get; set; }
    public string RecipientName { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }

    public EmailModel(string recipientName, string recipientEmail, string subject, string body)
    {
        RecipientEmail = recipientEmail;
        RecipientName = recipientName;
        Subject = subject;
        Body = body;
    }
}