using System.Net.Http;
using System.Threading.Tasks;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Test.System;

/// <summary>
/// All tests should run successfully using selenium with the chrome driver
/// For now the angular application have to be start manually, the .net server (backend) will be started automatically.
/// </summary>
public class ApplicationReachabilityTest : SeleniumTestBase
{
    [Test]
    public async Task HttpClientReachRootTest()
    {
        var handler = new HttpClientHandler();
        handler.ClientCertificateOptions = ClientCertificateOption.Manual;
        handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => true;

        var httpClient = new HttpClient(handler);

        var result = await httpClient.GetStringAsync(RootUrl);
        StringAssert.Contains("Schnitzel", result);
    }

    [Test]
    public void SeleniumReachRootTest()
    {
        Driver.Navigate().GoToUrl(RootUrl);
        
        new WebDriverWait(Driver, DefaultTimeOut)
            .Until(webDriver => webDriver.Url.StartsWith(RootUrl));
        
        new WebDriverWait(Driver, DefaultTimeOut).Until(executor =>
            ((IJavaScriptExecutor) executor)
            .ExecuteScript("return document.readyState")
            .Equals("complete"));
        
        Assert.AreEqual("Schnitzel", Driver.Title);
    }
}