using NUnit.Framework;
using Test.System.Pom;

namespace Test.System.AuthenicationTests;

/// <summary>
/// All tests should run successfully using selenium with the chrome driver
/// For now the angular application have to be start manually, the .net server (backend) will be started automatically.
/// </summary>
public class LoginTest : SeleniumTestBase
{
    private readonly string _loginUrl;

    public LoginTest()  
    {
        _loginUrl = RootUrl +  "/login";
    }
    
    [TestCase("admin", "Passwd1!")]
    public void SuccessfulLogin(string username, string password)
    {
        Driver.Navigate().GoToUrl(_loginUrl);
        LoginPage loginPage = new LoginPage(Driver, RootUrl);
        Assert.IsTrue(loginPage.AllDisplayed());
        loginPage.Login(username, password);
        
        /*SecuredPage securedPage = new(Driver, RootUrl);
        securedPage.WaitForUsernameDisplayed();
        Assert.AreEqual(username, securedPage.MyName);*/
    }
    
    [TestCase("klaus", "Passwd1!", true)]   // email address not confirmed
    [TestCase("admin", "1234", true)]       // wrong password
    [TestCase("susi", "Passwd1!", true)]    // wrong username
    [TestCase("", "", false)]               // empty password and username
    [TestCase("admin", "", false)]          // empty password
    [TestCase("", "Passwd1!", false)]       // empty username
    public void FailedLogin(string username, string password, bool displayMessage)
    {
        Driver.Navigate().GoToUrl(_loginUrl);
        LoginPage loginPage = new LoginPage(Driver, RootUrl);
        Assert.IsTrue(loginPage.AllDisplayed());
        loginPage.Login(username, password);
        
        if (displayMessage)
        {
            loginPage.WaitForLoginMessageDisplayed();
            Assert.IsTrue(loginPage.LoginMessageCheck("Benutzername und/oder Kennwort falsch", ""));
        }
        
        else
        {
            Assert.IsFalse(loginPage.LoginMessageDisplayed);
        }

        AssertFailedLogin();
    }


    private void AssertFailedLogin()
    {
        Driver.Navigate().GoToUrl(RootUrl);
        LoginPage loginPageAfterFailedLogin = new(Driver, RootUrl);
        Assert.IsTrue(loginPageAfterFailedLogin.AllDisplayed());
    }
}