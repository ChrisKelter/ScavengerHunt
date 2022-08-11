using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Test.Integration.Manager;

public class TeamManagerTest : TestBase
{
    private ITeamManager _teamManager = null!;
    private ApplicationUser _susi = null!;

    [SetUp]
    public async Task SetupManagerTest()
    {
        _teamManager = Scope.ServiceProvider.GetRequiredService<ITeamManager>();
        var userManager = Scope.ServiceProvider.GetRequiredService<IApplicationUserManager>();
        _susi = (await userManager.Load("susi"))!;
    }

    [Test]
    public async Task CreateManyTeams()
    {
        for (var i = 0; i < 1024; i++)
        {
            var team = await _teamManager.Create(i.ToString(), _susi);
            Assert.NotNull(team);
        }
    }
}