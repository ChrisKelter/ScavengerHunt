using OpenQA.Selenium;

namespace Test.System.Pom;

public class LoginPage : Pom
{
    private readonly IWebElement _username;
    private readonly IWebElement _password;
    private readonly IWebElement _submit;
    private readonly By _byMessageId = By.Id("login_failed_msg");
     private readonly By _byTimeOutId = By.Id("login_blocked_msg");

    public LoginPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/login")
    {
        _username = driver.FindElement(By.Id("login_username"));
        _password = driver.FindElement(By.Id("login_password"));
        _submit = driver.FindElement(By.Id("login"));
    }

    public static LoginPage Open(IWebDriver driver, string baseUrl)
    {
        driver.Navigate().GoToUrl(baseUrl+"/login");
        return new LoginPage(driver, baseUrl);
    }
    
    public void SetUsername(string username) => _username.SendKeys(username);
    public void SetPassword(string password) => _password.SendKeys(password);
    public void Submit() => _submit.Click();

    public void Login(string username, string password)
    {
        SetUsername(username);
        SetPassword(password);
        Submit();
    }
    
    public bool AllDisplayed() => AllDisplayed(_username, _password, _submit);

    public bool LoginMessageDisplayed => ElementDisplayed(_byMessageId);

    public void WaitForLoginMessage() => WaitForElementDisplayed(_byMessageId);

    public void WaitForTimeOutMessage() => WaitForElementDisplayed(_byTimeOutId);

    public bool LoginMessageCheck(string summary = "", string detail = "") =>
        MessageElementCheck(_byMessageId, summary, detail);

    public bool TimeOutMessageCheck(string id , string summary) =>
    _driver.FindElement(By.Id(id)).Text.Contains(summary);


    public bool LoginEnabledCheck(string id) =>
    _driver.FindElement(By.Id(id)).Enabled;

}