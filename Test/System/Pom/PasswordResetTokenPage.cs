using OpenQA.Selenium;

namespace Test.System.Pom;

public class PasswordResetTokenPage : Pom
{
    private IWebElement _username;
    private IWebElement _submit;
    private readonly By _byMessageId = By.Id("messages");

    public PasswordResetTokenPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/reset-password")
    {
        _username = driver.FindElement(By.Id("username"));
        _submit = driver.FindElement(By.Id("reset_token"));
    }

    private void SetUsername(string value) => _username.SendKeys(value);
    private void Submit() => _submit.Click();

    public void ResetPasswordTokenRequest(string username)
    {
        SetUsername(username);
        Submit();
    }

    public void WaitForMessage() => WaitForElementDisplayed(_byMessageId);

    public void CheckMessage(string summary = "", string detail = "") =>
        MessageElementCheck(By.Id("password_reset_msg"), summary, detail);
}