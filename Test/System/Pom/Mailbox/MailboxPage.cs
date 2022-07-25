using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom.Mailbox;

public class MailboxPage : Pom
{
    private IWebElement _massageList;
    private IWebDriver _driver;
    private IWebElement _signout;
    
    private IReadOnlyCollection<IWebElement>? UnreadMessages
    {
        get
        {
            try
            {
                return _driver.FindElements(By.XPath(MailboxConfig.UnReadMessageXPath));
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        }
    }
    
    private IWebElement? Message
    {
        get
        {
            try
            {
                return _driver.FindElement(By.XPath(MailboxConfig.MessageXPath));
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        }
    }
    public MailboxPage(IWebDriver driver) : base(driver, MailboxConfig.Url)
    {
        _driver = driver;
        _signout = driver.FindElement(By.Id(MailboxConfig.SignOutId));
        _massageList = driver.FindElement(By.Id(MailboxConfig.MessageListId));
    }

    public void SelectFirstUnreadMessage()
    {
        WaitForUnreadMessages();
        var firstMessage = UnreadMessages?.FirstOrDefault();
        if (firstMessage is not null)
        {
            firstMessage.Click();
        }
    }

    public void WaitForUnreadMessages() =>
        new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(_ => UnreadMessages?.Count > 0);

    public void WaitForMessage() =>
        new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(_ => Message?.Displayed == true);
        

    public void ClickOnConfirmLink()
    {
        _driver.SwitchTo().Frame(MailboxConfig.MessageIFrameName);
        WaitForMessage();
        var linkTag = Message?.FindElement(By.TagName("a"));
        linkTag?.Click();
        _driver.SwitchTo().DefaultContent();
        _driver.SwitchTo().Window(_driver.WindowHandles.First());
    }

    public void CloseTab()
    {
        _driver.Close();
        _driver.SwitchTo().Window(_driver.WindowHandles[0]);
    }

    public void SignOut() => _signout.Click();
}