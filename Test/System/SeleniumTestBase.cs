using System;
using DSCP.Manager;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Schnitzel.Manager;
using Test.Configuration;

namespace Test.System;

public abstract class SeleniumTestBase
{
    public static TimeSpan DefaultTimeOut = TimeSpan.FromSeconds(16);
    private SeleniumWebApplicationFactory<Program> _factory = null!;
    private IServiceScope _scope = null!;
    private IContextManager _contextManager = null!;
    private AngularClient _angularClient = null!;
    protected WebDriver Driver = null!;
    protected const string RootUrl = "https://localhost:44491";

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new SeleniumWebApplicationFactory<Program>();
        _scope = _factory.Services.CreateScope();
        _contextManager = _scope.ServiceProvider.GetRequiredService<IContextManager>();
        _angularClient = new AngularClient();
        //_angularClient.Start().Wait();
        
        TestContext.Error.WriteLine(_factory.CreateClient().BaseAddress);
        
        SetupWebDriver();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        Driver.Quit();
        _scope.Dispose();
        _factory.Dispose();
        _angularClient.Dispose();
    }

    [SetUp]
    public virtual void SetupTest()
    {
        // scope has to be created because we have deleted the database with the old scope.
        _scope = _factory.Services.CreateScope();
        _contextManager = _scope.ServiceProvider.GetRequiredService<IContextManager>();
        // create a new database and initialize data foreach test
        _contextManager.DbContext.Database.EnsureCreated();
        try
        {
            TestDbInitializer.Initialize(_scope.ServiceProvider).Wait();
        }
        catch (Exception)
        {
            Console.Error.WriteLine("Failed to insert data for test");
            throw;
        }
    }

    private void SetupWebDriver()
    {
        // in CI we only need a headless browser and we have to specify the path of the selenium driver
        if (Environment.GetEnvironmentVariable("CI") == "true")
        {
            const string driverPath = "/usr/lib/chromium/";
            const string driverExecutableFileName = "chromedriver";
            var service = ChromeDriverService.CreateDefaultService(driverPath, driverExecutableFileName);

            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("headless"); // no gui
            chromeOptions.AddArgument("no-sandbox"); // allow running as root
            chromeOptions.AddArgument("ignore-certificate-errors"); // don't have to install the dotnet test certificate

            // longer timeout, because university gitlab sometimes takes a while to launch chrome and chromedriver
            Driver = new ChromeDriver(service, chromeOptions, TimeSpan.FromSeconds(30));
        }
        else
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("allow-insecure-localhost");
            Driver = new ChromeDriver(chromeOptions);
        }
    }

    [TearDown]
    public void TearDownTest()
    {
        try
        {
            ResetWebDriverState();
            // delete database after each test
            _contextManager.DbContext.Database.EnsureDeleted();
        }
        catch (Exception e)
        {
            TestContext.WriteLine(e);
        }
    }

    private void ResetWebDriverState()
    {
        Driver.Manage().Cookies.DeleteAllCookies();
        Driver.ExecuteScript("try{window?.localStorage?.clear()}catch(e){}");
        Driver.ExecuteScript("try{window?.sessionStorage?.clear()}catch(e){}");
    }
}