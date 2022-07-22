using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom;

public abstract class Pom
{
    protected IWebDriver _driver;
    protected string _url;

    protected Pom(IWebDriver driver, string url)
    {
        _url = url;
        _driver = driver;

        new WebDriverWait(driver, SeleniumTestBase.DefaultTimeOut)
            .Until(webDriver => webDriver.Url.StartsWith(_url));

        WaitForReadyState();
    }

    protected void WaitForReadyState()
    {
        new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(executor =>
            ((IJavaScriptExecutor) executor)
            .ExecuteScript("return document.readyState")
            .Equals("complete"));
    }

    protected static bool AllDisplayed(params IWebElement[] elements) => elements.All(e => e.Displayed);

    public IWebElement? NullableElement(By by)
    {
        try
        {
            return _driver.FindElement(by);
        }
        catch (NoSuchElementException)
        {
            return null;
        }
    }

    public bool ElementDisplayed(By by) => NullableElement(by)?.Displayed == true;

    public void WaitForElementDisplayed(By by) =>
        new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(_ => ElementDisplayed(by));

    public bool MessageElementCheck(By by, string summary = "", string detail = "")
    {
        var msgEl = NullableElement(by);
        var eval = true;
        if (!string.IsNullOrEmpty(detail))
        {
            var detailElement = msgEl?.FindElement(By.ClassName("p-message-detail"));
            eval = detailElement?.Text == detail;
        }

        if (!string.IsNullOrEmpty(summary))
        {
            var summaryElement = msgEl?.FindElement(By.ClassName("p-message-summary"));
            eval = summaryElement?.Text == summary;
        }

        return eval;
    }
}