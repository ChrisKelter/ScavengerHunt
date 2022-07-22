using NUnit.Framework;
using Test.System.Pom;
using Test.System.Pom.Mailbox;

namespace Test.System.AuthenicationTests;

public class ConfirmEmailTest : SeleniumTestBase
{
    private readonly string _registerUrl;

    public ConfirmEmailTest()
    {
        _registerUrl = RootUrl +  "/register";
    }

    [Test]
    public void SuccessFullConfirmEmail()
    {
        Driver.Navigate().GoToUrl(_registerUrl);
        RegistrationPage registrationPage = new RegistrationPage(Driver, RootUrl);
        registrationPage.Register("username", "firstname", "lastname", "dscp.test-receiver@kelter.at", "Male", "Passwd1!", "Passwd1!");
        
        registrationPage.WaitForRegisterSuccessMessage();
        Assert.IsTrue(registrationPage.RegisterSuccessMessageDisplayed);

        Driver.Navigate().GoToUrl(MailboxConfig.Url);
        MailboxLoginPage mailboxLoginPage = new MailboxLoginPage(Driver);
        Assert.IsTrue(mailboxLoginPage.AllDisplayed());
        mailboxLoginPage.Login();
        
        MailboxPage mailboxPage = new MailboxPage(Driver);
        mailboxPage.SelectFirstUnreadMessage();
        mailboxPage.ClickOnConfirmLink();
        mailboxPage.SignOut();
        mailboxPage.CloseTab();

        LoginPage loginPage = new LoginPage(Driver, RootUrl);
        loginPage.AllDisplayed();
        loginPage.WaitForLoginMessageDisplayed();
        Assert.IsTrue(loginPage.LoginMessageDisplayed);
        Assert.IsTrue(loginPage.LoginMessageCheck("Email-Adresse bestätigt", "Ihre Email-Adresse wurde erfolgreich bestätigt. Sie können sich nun anmelden."));
    }
}