using OpenQA.Selenium;

namespace Test.System.Pom.Mailbox;

public class MailboxLoginPage : Pom
{
    private IWebElement _username;
    private IWebElement _password;
    private IWebElement _submit;
    
    public MailboxLoginPage(IWebDriver driver) : base(driver, MailboxConfig.Url)
    {
        _username = driver.FindElement(By.Id(MailboxConfig.UsernameId));
        _password = driver.FindElement(By.Id(MailboxConfig.PasswordId));
        _submit = driver.FindElement(By.Id(MailboxConfig.SubmitId));
    }

    public void SetUsername(string value) => _username.SendKeys(value);
    public void SetPassword(string value) => _password.SendKeys(value);
    public void Submit() => _submit.Submit();
    
    public bool AllDisplayed() => AllDisplayed(_username, _password, _submit);

    public void Login(string username = "", string password = "")
    {
        var useUsername = string.IsNullOrEmpty(username) ? MailboxConfig.Email : username;
        var usePassword = string.IsNullOrEmpty(password) ? MailboxConfig.Password : password;
        
        SetUsername(useUsername);
        SetPassword(usePassword);
        Submit();
    }
}