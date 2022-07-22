using OpenQA.Selenium;

namespace Test.System.Pom;

public class PasswordResetPage : Pom
{
    private IWebElement _password;
    private IWebElement _passwordConfirm;
    private IWebElement _submit;
    private readonly By _byMessageId = By.Id("messages");
    public PasswordResetPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/reset-password")
    {
        _password = driver.FindElement(By.Id("password"));
        _passwordConfirm = driver.FindElement(By.Id("passwordConfirm"));
        _submit = driver.FindElement(By.Id("reset_password"));
    }
    
    public void SetPassword(string value) => _password.SendKeys(value);
    public void SetPasswordConfirm(string value) => _passwordConfirm.SendKeys(value);
    public void Submit() => _submit.Click();

    public void ResetPassword(string password, string passwordConfirm)
    {
        SetPassword(password);
        SetPasswordConfirm(passwordConfirm);
        Submit();
    }
    
    public void WaitForMessage() => WaitForElementDisplayed(By.Id("password_reset_msg"));

    public void CheckMessage(string summary = "", string detail = "") =>
        MessageElementCheck(By.Id("password_reset_msg"), summary, detail);
}