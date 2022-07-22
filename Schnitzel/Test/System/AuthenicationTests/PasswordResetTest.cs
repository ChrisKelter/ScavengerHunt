using NUnit.Framework;
using Test.System.Pom;
using Test.System.Pom.Mailbox;

namespace Test.System;

public class PasswordResetTest : SeleniumTestBase
{
    private readonly string _passwordResetUrl;
    private readonly string _loginUrl;

    public PasswordResetTest()
    {
        _passwordResetUrl = RootUrl +  "/reset-password";
        _loginUrl = RootUrl + "/login";
    }
    
    [TestCase("admin", "Passwd2!")]
    [TestCase("admin", "Passwd3!")]
    public void SuccessFullResetPassword(string username, string password)
    {
        // TODO demonstrate login with old password
        Driver.Navigate().GoToUrl(_passwordResetUrl);
        PasswordResetTokenPage passwordResetTokenPage = new PasswordResetTokenPage(Driver, RootUrl);
        passwordResetTokenPage.ResetPasswordTokenRequest(username);
        
        passwordResetTokenPage.WaitForMessage();
        passwordResetTokenPage.CheckMessage("Password reset", "A email with further instructions should have been sent. Please check your mailbox.");
        
        Driver.Navigate().GoToUrl(MailboxConfig.Url);
        MailboxLoginPage mailboxLoginPage = new MailboxLoginPage(Driver);
        Assert.IsTrue(mailboxLoginPage.AllDisplayed());
        mailboxLoginPage.Login();
        
        MailboxPage mailboxPage = new MailboxPage(Driver);
        mailboxPage.SelectFirstUnreadMessage();
        mailboxPage.ClickOnConfirmLink();
        mailboxPage.SignOut();
        mailboxPage.CloseTab();

        PasswordResetPage passwordResetPage = new PasswordResetPage(Driver, RootUrl);
        passwordResetPage.ResetPassword(password, password);

        LoginPage loginPage = new LoginPage(Driver, RootUrl);
        loginPage.AllDisplayed();
        loginPage.WaitForLoginMessageDisplayed();
        Assert.IsTrue(loginPage.LoginMessageDisplayed);
        Assert.IsTrue(loginPage.LoginMessageCheck( "Kennwort zurückgesetzt", "Ihr Kennwort wurde erfolgreich geändert. Sie können sich nun mit Ihrem neuen Kennwort anmelden."));
        
        loginPage.Login(username, password);
        /*SecuredPage securedPage = new SecuredPage(Driver, RootUrl);
        Assert.AreEqual(username, securedPage.MyName);*/
    }
}