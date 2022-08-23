using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using static Schnitzel.Manager.impl.TeamManager;

namespace Test.Integration.Manager;

public class TeamManagerTest : TestBase
{
    private ITeamManager _teamManager = null!;
    private IApplicationUserManager _userManager = null!;

    [SetUp]
    public void SetupManagerTest()
    {
        _teamManager = Scope.ServiceProvider.GetRequiredService<ITeamManager>();
        _userManager = Scope.ServiceProvider.GetRequiredService<IApplicationUserManager>();
        Scope.ServiceProvider.GetRequiredService<ISubjectManager>();
    }

    [TestCase("Team Susi", "susi")]
    [TestCase("Team max", "max")]
    [TestCase("Team admin", "admin")]
    public async Task CreateTeam(string name, string creatorName)
    {
        var creator = (await _userManager.Load(creatorName))!;

        var result = await _teamManager.Create(name, creator);

        Assert.IsTrue(result.IsSuccess);
        var team = result.Value;

        Assert.IsNotNull(team);
        Assert.IsTrue(team.Members.Contains(creator));
        Assert.AreEqual(creator.Subject, team.Subject);
        Assert.AreEqual(name, team.Name);
        Assert.AreEqual(TeamStatus.Lobby, team.Status);
    }

    [Test]
    public async Task CreateTeamEmptyName()
    {
        var creator = (await _userManager.Load("susi"))!;

        var result = await _teamManager.Create("", creator);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<NameEmptyError>(result);
    }

    [Test]
    public async Task CreateTeamExistingName()
    {
        var creator = (await _userManager.Load("susi"))!;
        await _teamManager.Create("a", creator);

        var result = await _teamManager.Create("a", creator);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<NameTakenError>(result);
    }

    [Test]
    public async Task JoinTeam()
    {
        var creator = (await _userManager.Load("admin"))!;
        var joiner = new ApplicationUser
            { UserName = "joiner", FirstName = "", LastName = "", Subject = creator.Subject };
        await _userManager.Create(joiner);
        var accessCode = (await _teamManager.Create("a", creator)).Value.AccessCode;

        var result = await _teamManager.Join(accessCode, joiner);

        Assert.IsTrue(result.IsSuccess);
        var team = result.Value;
        Assert.IsNotNull(team);
        Assert.IsTrue(team.Members.Contains(creator));
        Assert.IsTrue(team.Members.Contains(joiner));
    }

    [Test]
    public async Task JoinTeamInvalidSubject()
    {
        var creator = (await _userManager.Load("susi"))!;
        var max = (await _userManager.Load("max"))!;
        var accessCode = (await _teamManager.Create("a", creator)).Value.AccessCode;

        var result = await _teamManager.Join(accessCode, max);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidSubjectError>(result);
    }

    [Test]
    public async Task JoinTeamInvalidAccessCode()
    {
        var max = (await _userManager.Load("max"))!;

        var result = await _teamManager.Join("000000", max);

        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<InvalidAccessCodeError>(result);
    }

    [Test]
    public async Task LeaveTeam()
    {
        var creator = (await _userManager.Load("susi"))!;
        var joiner = new ApplicationUser
            { UserName = "joiner", FirstName = "", LastName = "", Subject = creator.Subject };
        await _userManager.Create(joiner);
        var team = (await _teamManager.Create("a", creator)).Value;
        var accessCode = team.AccessCode;
        await _teamManager.Join(accessCode, joiner);

        var result = await _teamManager.Leave(joiner);
        Assert.IsTrue(result.IsSuccess);
        Assert.IsFalse(team.Members.Contains(joiner));
        Assert.IsTrue(team.Members.Contains(creator));
    }

    [Test]
    public async Task LeaveTeamLast()
    {
        var user = (await _userManager.Load("susi"))!;
        await _teamManager.Create("a", user);
        var result = await _teamManager.Leave(user);
        Assert.IsTrue(result.IsSuccess);
    }

    [Test]
    public async Task LeaveTeamNotInTeam()
    {
        var user = (await _userManager.Load("susi"))!;
        var result = await _teamManager.Leave(user);
        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<NotInTeamError>(result);
    }

    [Test]
    public async Task LoadTeamNotInTeam()
    {
        var creator = (await _userManager.Load("susi"))!;
        var result = await _teamManager.Leave(creator);
        Assert.IsFalse(result.IsSuccess);
        Assert.IsInstanceOf<NotInTeamError>(result);
    }

    [Test]
    public async Task LoadTeam()
    {
        var user = (await _userManager.Load("susi"))!;
        await _teamManager.Create("a", user);

        var team = await _teamManager.Load(user);
        Assert.IsNotNull(team);
        Assert.AreEqual("a", team!.Name);
    }

    [Test]
    public async Task CreateManyTeams()
    {
        var creator = (await _userManager.Load("susi"))!;

        for (var i = 0; i < 4096; i++)
        {
            var res = await _teamManager.Create(i.ToString(), creator);
            Assert.IsTrue(res.IsSuccess);
            Assert.NotNull(res.Value);
        }
    }
}