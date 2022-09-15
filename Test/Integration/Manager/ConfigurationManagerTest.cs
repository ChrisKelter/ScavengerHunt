using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Manager;

namespace Test.Integration.Manager;

public class ConfigurationManagerTest : TestBase
{
    private IConfigurationManager _configurationManager = null!;
    private IContextManager _contextManager = null!;
    [SetUp]
    public void SetupManagerTest()
    {
        _configurationManager = Scope.ServiceProvider.GetRequiredService<IConfigurationManager>();
        _contextManager = Scope.ServiceProvider.GetRequiredService<IContextManager>();
    }

    [Test]
    public async Task LoadingNotExistingConfiguration()
    {
        var config = await _configurationManager.Load();
        Assert.NotNull(config);
        Assert.IsFalse(config.Active);
        Assert.AreEqual(5, config.MinPoints);
        Assert.AreEqual(10, config.MaxPoints);
        Assert.AreEqual(2, config.DifferencePoints);
        Assert.IsTrue(config.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(config.UpdateObjectDateTime < DateTime.Now);
    }

    [Test]
    public async Task LoadingExistingConfiguration()
    {
        var config = new Schnitzel.Data.Model.Configuration()
        {
            Active = true,
            MinPoints = 1,
            MaxPoints = 5,
            DifferencePoints = 1
        };
        var res = await _contextManager.Create(config);
        Assert.IsTrue(res.Succeeded);
        var loadedConfig = await _configurationManager.Load();
        Assert.NotNull(loadedConfig);
        Assert.AreEqual(config.Active, loadedConfig.Active);
        Assert.AreEqual(config.MinPoints, loadedConfig.MinPoints);
        Assert.AreEqual(config.MaxPoints, loadedConfig.MaxPoints);
        Assert.AreEqual(config.CreateObjectDateTime, loadedConfig.CreateObjectDateTime);
        Assert.AreEqual(config.UpdateObjectDateTime, loadedConfig.UpdateObjectDateTime);
    }

    [Test]
    public async Task UpdateConfiguration()
    {
        var config = await _configurationManager.Load();
        Assert.NotNull(config);
        config.Active = true;
        config.DifferencePoints = 3;
        config.MaxPoints = 20;
        config.MinPoints = 10;
        config.MaxPlayers = 4;
        var updateDate = config.UpdateObjectDateTime;
        var createDate = config.CreateObjectDateTime;
        var res = await _configurationManager.Update(config);
        Assert.IsTrue(res.Succeeded);
        Assert.IsTrue(config.Active);
        Assert.AreEqual(10, config.MinPoints);
        Assert.AreEqual(20, config.MaxPoints);
        Assert.AreEqual(3, config.DifferencePoints);
        Assert.AreEqual(4, config.MaxPlayers);
        Assert.AreEqual(createDate, config.CreateObjectDateTime);
        Assert.IsTrue(updateDate < config.UpdateObjectDateTime);
        
        var loadedConfig = await _configurationManager.Load();
        Assert.NotNull(loadedConfig);
        Assert.AreEqual(config.Active, loadedConfig.Active);
        Assert.AreEqual(config.MinPoints, loadedConfig.MinPoints);
        Assert.AreEqual(config.MaxPoints, loadedConfig.MaxPoints);
        Assert.AreEqual(config.CreateObjectDateTime, loadedConfig.CreateObjectDateTime);
        Assert.AreEqual(config.UpdateObjectDateTime, loadedConfig.UpdateObjectDateTime);
        Assert.AreEqual(config.MaxPlayers, loadedConfig.MaxPlayers);
    }

    [Test]
    public async Task UpdateUntrackedConfiguration()
    {
        var config = new Schnitzel.Data.Model.Configuration()
        {
            Active = true,
            MinPoints = 1,
            MaxPoints = 5,
            DifferencePoints = 1
        };
        var res = await _configurationManager.Update(config);
        Assert.IsFalse(res.Succeeded);
    }
}