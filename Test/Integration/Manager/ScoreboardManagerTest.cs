using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.impl;

namespace Test.Integration.Manager;

public class ScoreboardManagerTest : TestBase
{
    private ITeamManager _teamManager = null!;
    private IApplicationUserManager _userManager = null!;
    private IGameManager _gameManager = null!;
    private IScoreboardManager _scoreboardManager = null!;

    [SetUp]
    public void SetupManagerTest()
    {
        _teamManager = Scope.ServiceProvider.GetRequiredService<ITeamManager>();
        _userManager = Scope.ServiceProvider.GetRequiredService<IApplicationUserManager>();
        _gameManager = Scope.ServiceProvider.GetRequiredService<IGameManager>();
        _scoreboardManager = Scope.ServiceProvider.GetRequiredService<IScoreboardManager>();
    }

    [TestCase("susi")]
    public async Task UserNotInTeam(string userName)
    {
        var user = (await _userManager.Load(userName))!;

        var result = await _scoreboardManager.Load(user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<ScoreboardManager.NotInTeamError>(result);
    }

    [TestCase("max")]
    [TestCase("susi")]
    [TestCase("admin")]
    public async Task GameNotStarted(string userName)
    {
        var user = (await _userManager.Load(userName))!;
        await _teamManager.Create($"Team of {userName}", user);

        var result = await _scoreboardManager.Load(user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<ScoreboardManager.InvalidStatusError>(result);
    }

    [TestCase("max")]
    [TestCase("susi")]
    [TestCase("admin")]
    public async Task EmptyScoreboardUser(string userName)
    {
        var max = await StartGame(userName);

        var (scoreBoardEntries, isSuccess, _) = await _scoreboardManager.Load(max);

        Assert.IsTrue(isSuccess);
        Assert.IsEmpty(scoreBoardEntries);
    }

    [TestCase("max", "place-03")]
    [TestCase("admin", "place-04")]
    [TestCase("susi", "place-05")]
    public async Task OneCapture(string userName, string placeCode)
    {
        var user = await StartGame(userName);
        await _gameManager.Submit(placeCode, user);

        var (scoreBoardEntries, isSuccess, _) = await _scoreboardManager.Load(user);

        Assert.IsTrue(isSuccess);
        Assert.AreEqual(1, scoreBoardEntries.Count);
        Assert.AreEqual(user.Team!.Name, scoreBoardEntries.Single().Name);
        Assert.IsTrue(scoreBoardEntries.Single().Score > 0);
    }

    [TestCase("mathematik")]
    [TestCase("informatik")]
    [TestCase("physik")]
    [TestCase("lehramt")]
    public async Task EmptyScoreboardAdmin(string subjectId)
    {
        var (scoreBoardEntries, isSuccess, _) = await _scoreboardManager.LoadWithDetails(subjectId);

        Assert.IsTrue(isSuccess);
        Assert.IsEmpty(scoreBoardEntries);
    }  
    
    [Test]
    public async Task InvalidSubjectAdmin()
    {
        var result = await _scoreboardManager.LoadWithDetails("invalid");

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<ScoreboardManager.InvalidSubjectError>(result);
    }

    [TestCase("mathematik", "max", "place-03")]
    [TestCase("informatik", "admin", "place-04")]
    [TestCase("physik", "susi", "place-05")]
    public async Task OneCaptureScoreboardAdmin(string subjectId, string userName, string placeCode)
    {
        var user = await StartGame(userName);
        await _gameManager.Submit(placeCode, user);

        var (scoreBoardEntries, isSuccess, _) = await _scoreboardManager.LoadWithDetails(subjectId);

        Assert.IsTrue(isSuccess);
        Assert.AreEqual(1, scoreBoardEntries.Count);
        Assert.AreEqual(user.Team!.Name, scoreBoardEntries.Single().Name);
        Assert.IsTrue(scoreBoardEntries.Single().Score > 0);
        Assert.IsTrue(scoreBoardEntries.Any(entry => entry.Members.Any(m => m.Contains(userName))));
    }

    private async Task<ApplicationUser> StartGame(string userName)
    {
        await SetGameStatus(true);
        var user = (await _userManager.Load(userName))!;
        await _teamManager.Create($"Team of {userName}", user);
        await _gameManager.Start(user);
        return user;
    }
    
    private async Task SetGameStatus(bool active)
    {
        var configManager = Scope.ServiceProvider.GetRequiredService<IConfigurationManager>();
        var configuration = (await configManager.Load())!;
        configuration.Active = active;
        await configManager.Update(configuration);
    }
}