using OpenQA.Selenium;

namespace Test.System.Pom;

public class LoginPage : Pom
{
    private readonly IWebElement _username;
    private readonly IWebElement _password;
    private readonly IWebElement _submit;
    private readonly IWebElement _registerButton;
    private readonly By _byMessageId = By.Id("messages");


    public LoginPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/login")
    {
        _username = driver.FindElement(By.Id("username"));
        _password = driver.FindElement(By.Id("password"));
        _submit = driver.FindElement(By.Id("login"));
        _registerButton = driver.FindElement(By.Id("register"));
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

    public void Register()
    {
        _registerButton.Click();
    }
    
    public bool AllDisplayed() => AllDisplayed(_username, _password, _submit);

    public bool LoginMessageDisplayed => ElementDisplayed(_byMessageId);

    public void WaitForLoginMessageDisplayed() => WaitForElementDisplayed(_byMessageId);
    

    public bool LoginMessageCheck(string summary = "", string detail = "") =>
        MessageElementCheck(_byMessageId, summary, detail);

    public bool TimeOutMessageCheck(string id , string summary) =>
    _driver.FindElement(By.Id(id)).Text.Contains(summary);


    public bool LoginEnabledCheck(string id) =>
    _driver.FindElement(By.Id(id)).Enabled;

}