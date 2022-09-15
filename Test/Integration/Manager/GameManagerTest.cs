using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using static Schnitzel.Manager.impl.GameManager;

namespace Test.Integration.Manager;

public class GameManagerTest : TestBase
{
    private IApplicationUserManager _userManager = null!;
    private IGameManager _gameManager = null!;
    private ITeamManager _teamManager = null!;

    private const string InformatikUser = "admin";
    private const string PhysikUser = "susi";
    private const string MatheUser = "max";

    private const string InformatikPlace = "place-04";
    private const string PhysikPlace = "place-05";
    private const string MathePlace = "place-03";
    private const string LehramtPlace = "place-06";
    
    private const string CommonPlace = "place-01";
    private const string CommonPlaceUniquePoints = "place-02";
    
    private const string MathPlaceName = "Place for Math";


    [SetUp]
    public async Task SetupManagerTest()
    {
        _userManager = Scope.ServiceProvider.GetRequiredService<IApplicationUserManager>();
        _gameManager = Scope.ServiceProvider.GetRequiredService<IGameManager>();
        _teamManager = Scope.ServiceProvider.GetRequiredService<ITeamManager>();
        await SetGameStatus(true);
    }

    [Test]
    public async Task StartGame()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);

        var result = await _gameManager.Start(user);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(TeamStatus.Searching, user.Team?.Status);
    }
    
    
    [Test]
    public async Task StartGameNoTeam()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Leave(user);
        var result = await _gameManager.Start(user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<NotInTeamError>(result);
    }

    [Test]
    public async Task StartStartedGame()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);

        var result = await _gameManager.Start(user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidStatusError>(result);
    }

    [Test]
    public async Task LoadLobbyGameState()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);

        var result = await _gameManager.Load(user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidStatusError>(result);
    }

    [Test]
    public async Task StartInactiveGame()
    {
        await SetGameStatus(false);
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);

        var result = await _gameManager.Load(user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidStatusError>(result);
    }

    [Test]
    public async Task LoadBeginGameStatus()
    {
        var user1 = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user1);
        var user = user1;
        await _gameManager.Start(user);

        var (gameStatus, isSuccess, _) = await _gameManager.Load(user);

        Assert.IsTrue(isSuccess);
        Assert.IsEmpty(gameStatus.Found);
        Assert.AreEqual(3, gameStatus.NotFound.Count);
    }

    [Test]
    public async Task SubmitInvalidCode()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);

        var result = await _gameManager.Submit("invalid", user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidCodeError>(result);
    }
    
  [Test]
    public async Task SubmitCodeInactiveGame()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);
        await SetGameStatus(false);

        var result = await _gameManager.Submit(CommonPlace, user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidStatusError>(result);
    }

    [TestCase(MatheUser, MathePlace)]
    [TestCase(InformatikUser, InformatikPlace)]
    [TestCase(PhysikUser, PhysikPlace)]
    public async Task SubmitValidSubject(string username, string code)
    {
        var user = (await _userManager.Load(username))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);

        var result = await _gameManager.Submit(code, user);

        Assert.IsTrue(result.IsSuccess);
    }

    [Test, Combinatorial]
    public async Task SubmitValidForAll(
        [Values(MatheUser, InformatikUser, PhysikUser)]
        string username,
        [Values(CommonPlace, CommonPlaceUniquePoints)]
        string code)
    {
        var user = (await _userManager.Load(username))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);

        var result = await _gameManager.Submit(code, user);

        Assert.IsTrue(result.IsSuccess);
    }


    [TestCase(MatheUser, InformatikPlace)]
    [TestCase(MatheUser, PhysikPlace)]
    [TestCase(MatheUser, LehramtPlace)]
    [TestCase(InformatikUser, MathePlace)]
    [TestCase(InformatikUser, PhysikPlace)]
    [TestCase(InformatikUser, LehramtPlace)]
    [TestCase(PhysikUser, InformatikPlace)]
    [TestCase(PhysikUser, MathePlace)]
    [TestCase(PhysikUser, LehramtPlace)]
    public async Task SubmitInvalidSubject(string username, string code)
    {
        var user = (await _userManager.Load(username))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);

        var result = await _gameManager.Submit(code, user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidSubjectError>(result);
    }


    [Test]
    public async Task ReSubmit()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);
        await _gameManager.Submit(MathePlace, user);


        var result = await _gameManager.Submit(MathePlace, user);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<ResubmitError>(result);
    }
    
    [Test]
    public async Task LoadGameStatusAfterSubmit()
    {
        var user = (await _userManager.Load(MatheUser))!;
        await _teamManager.Create("team", user);
        await _gameManager.Start(user);
        await _gameManager.Submit(MathePlace, user);

        var (gameStatus, isSuccess, _) = await _gameManager.Load(user);

        Assert.IsTrue(isSuccess);
        Assert.IsTrue(gameStatus.Found.Any(p=> p.Name.Equals(MathPlaceName)));
        Assert.IsFalse(gameStatus.NotFound.Any(p=> p.Name.Equals(MathPlaceName)));
    }    
    
    [Test]
    public async Task DecreasingPoints()
    {
        var userA = (await _userManager.Load(MatheUser))!;
        var userB = (await _userManager.Load(PhysikUser))!;
        await _teamManager.Create("teamA", userA);
        await _teamManager.Create("teamB", userB);
        await _gameManager.Start(userA);
        await _gameManager.Start(userB);
        await _gameManager.Submit(CommonPlace, userA);
        await _gameManager.Submit(CommonPlace, userB);

        var (gameStatusA, _, _) = await _gameManager.Load(userA);
        var (gameStatusB, _, _) = await _gameManager.Load(userB);

        var pointsA = gameStatusA.Found.First().Points;
        var pointsB = gameStatusB.Found.First().Points;
        
        Assert.IsTrue(pointsA > 0);
        Assert.IsTrue(pointsB > 0);
        Assert.IsTrue(pointsA > pointsB);
    }
    
    private async Task SetGameStatus(bool active)
    {
        var configManager = Scope.ServiceProvider.GetRequiredService<IConfigurationManager>();
        var configuration = (await configManager.Load())!;
        configuration.Active = active;
        await configManager.Update(configuration);
    }
    
}