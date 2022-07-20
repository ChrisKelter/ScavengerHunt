namespace Test.System.Pom.Mailbox;

public class MailboxConfig
{
    public const string Url = "https://webmail.world4you.com";
    public const string Email = "dscp.test-receiver@kelter.at";
    public const string Password = "MRV$1qTJmk";

    public const string UsernameId = "rcmloginuser";
    public const string PasswordId = "rcmloginpwd";
    public const string SubmitId = "rcmloginsubmit";

    public const string SignOutId = "rcmbtn104";

    public const string MessageListId = "messagelist";
    //public const string UnReadMessageXPath = "//*[@class='message unread']";
    public const string UnReadMessageXPath = "//*[contains(@class, 'message unread')]";
    public const string AddressFromMessageXpath = "//td[2]/span[1]/span/span";

    public const string MessageIFrameName = "messagecontframe";
    public const string MessageXPath = "//*[@id='messagebody']/div/div";
}