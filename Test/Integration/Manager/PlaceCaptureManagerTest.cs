using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Manager;

namespace Test.Integration.Manager;

public class PlaceCaptureManagerTest : TestBase
{
    private IPlaceCaptureManager _placeCaptureManager = null!;
    private IContextManager _contextManager = null!;
    private IApplicationUserManager _applicationUserManager = null!;
    private ITeamManager _teamManager = null!;
    private IPlaceManager _placeManager = null!;
    [SetUp]
    public void SetupUserManagerTests()
    {
        _placeCaptureManager = Scope.ServiceProvider.GetRequiredService<IPlaceCaptureManager>();
        _contextManager = Scope.ServiceProvider.GetRequiredService<IContextManager>();
        _applicationUserManager = Scope.ServiceProvider.GetRequiredService<IApplicationUserManager>();
        _teamManager = Scope.ServiceProvider.GetRequiredService<ITeamManager>();
        _placeManager = Scope.ServiceProvider.GetRequiredService<IPlaceManager>();
    }

    [Test]
    public async Task CapturePlacePlacePointsNotExitsTest()
    {
        var max = await _applicationUserManager.Load("max");
        Assert.NotNull(max);
        var team = await _teamManager.Load(max);
        Assert.NotNull(team);
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);

        var containsCapture = await _contextManager.DbContext.PlaceCapture
            .AnyAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.IsFalse(containsCapture);
        
        var res = await _placeCaptureManager.Create(place, team);
        Assert.IsTrue(res.Succeeded);
        
        var placeCapture = await _contextManager.DbContext.PlaceCapture
            .FirstAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.NotNull(placeCapture);
        Assert.AreEqual(10, placeCapture.Points);
        Assert.AreEqual(team, placeCapture.Team);
        Assert.AreEqual(place, placeCapture.Place);
        Assert.IsTrue(placeCapture.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placeCapture.UpdateObjectDateTime < DateTime.Now);
    }
    
    [Test]
    public async Task CapturePlacePlacePointsExitsTest()
    {
        var max = await _applicationUserManager.Load("max");
        Assert.NotNull(max);
        var teamMax = await _teamManager.Load(max);
        Assert.NotNull(teamMax);
        var admin = await _applicationUserManager.Load("admin");
        Assert.NotNull(admin);
        var teamAdmin = await _teamManager.Load(admin);
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);

        var containsCapture = await _contextManager.DbContext.PlaceCapture
            .AnyAsync(e => e.Place.Id == place.Id && e.Team.Id == teamMax.Id);
        Assert.IsFalse(containsCapture);
        containsCapture = await _contextManager.DbContext.PlaceCapture
            .AnyAsync(e => e.Place.Id == place.Id && e.Team.Id == teamAdmin.Id);
        Assert.IsFalse(containsCapture);
        
        var res = await _placeCaptureManager.Create(place, teamMax);
        Assert.IsTrue(res.Succeeded);
        
        var placeCapture = await _contextManager.DbContext.PlaceCapture
            .FirstAsync(e => e.Place.Id == place.Id && e.Team.Id == teamMax.Id);
        Assert.NotNull(placeCapture);
        Assert.AreEqual(10, placeCapture.Points);
        Assert.AreEqual(teamMax, placeCapture.Team);
        Assert.AreEqual(place, placeCapture.Place);
        Assert.IsTrue(placeCapture.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placeCapture.UpdateObjectDateTime < DateTime.Now);

        res = await _placeCaptureManager.Create(place, teamAdmin);
        Assert.IsTrue(res.Succeeded);
        
        placeCapture = await _contextManager.DbContext.PlaceCapture
            .FirstAsync(e => e.Place.Id == place.Id && e.Team.Id == teamAdmin.Id);
        Assert.NotNull(placeCapture);
        Assert.AreEqual(8, placeCapture.Points);
        Assert.AreEqual(teamAdmin, placeCapture.Team);
        Assert.AreEqual(place, placeCapture.Place);
        Assert.IsTrue(placeCapture.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placeCapture.UpdateObjectDateTime < DateTime.Now);
    }
    
    [Test]
    public async Task CapturePlaceUniquePlaceTest()
    {
        var max = await _applicationUserManager.Load("max");
        Assert.NotNull(max);
        var team = await _teamManager.Load(max);
        Assert.NotNull(team);
        var place = await _placeManager.Load("place-02");
        Assert.NotNull(place);
        
        var containsCapture = await _contextManager.DbContext.PlaceCapture
            .AnyAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.IsFalse(containsCapture);

        var res = await _placeCaptureManager.Create(place, team);
        Assert.IsTrue(res.Succeeded);
        
        var placeCapture = await _contextManager.DbContext.PlaceCapture
            .FirstAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.NotNull(placeCapture);
        Assert.AreEqual(5, placeCapture.Points);
        Assert.AreEqual(team, placeCapture.Team);
        Assert.AreEqual(place, placeCapture.Place);
        Assert.IsTrue(placeCapture.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placeCapture.UpdateObjectDateTime < DateTime.Now);
    }
    
    [Test]
    public async Task CapturePlaceAlreadyCapturedTest()
    {
        var max = await _applicationUserManager.Load("max");
        Assert.NotNull(max);
        var team = await _teamManager.Load(max);
        Assert.NotNull(team);
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        
        var containsCapture = await _contextManager.DbContext.PlaceCapture
            .AnyAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.IsFalse(containsCapture);

        var res = await _placeCaptureManager.Create(place, team);
        Assert.IsTrue(res.Succeeded);
        
        var placeCapture = await _contextManager.DbContext.PlaceCapture
            .FirstAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.NotNull(placeCapture);
        Assert.AreEqual(10, placeCapture.Points);
        Assert.AreEqual(team, placeCapture.Team);
        Assert.AreEqual(place, placeCapture.Place);
        Assert.IsTrue(placeCapture.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placeCapture.UpdateObjectDateTime < DateTime.Now);
        
        res = await _placeCaptureManager.Create(place, team);
        Assert.IsFalse(res.Succeeded);
        
        placeCapture = await _contextManager.DbContext.PlaceCapture
            .FirstAsync(e => e.Place.Id == place.Id && e.Team.Id == team.Id);
        Assert.NotNull(placeCapture);
        Assert.AreEqual(10, placeCapture.Points);
        Assert.AreEqual(team, placeCapture.Team);
        Assert.AreEqual(place, placeCapture.Place);
        Assert.IsTrue(placeCapture.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placeCapture.UpdateObjectDateTime < DateTime.Now);
    }
    
    [Test]
    public async Task ExistsFalse()
    {
        var max = await _applicationUserManager.Load("max");
        Assert.NotNull(max);
        var team = await _teamManager.Load(max);
        Assert.NotNull(team);
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);

        var exists = await _placeCaptureManager.Exists(place, team);
        Assert.IsFalse(exists);
    }
    
    [Test]
    public async Task ExistsTrue()
    {
        var max = await _applicationUserManager.Load("max");
        Assert.NotNull(max);
        var team = await _teamManager.Load(max);
        Assert.NotNull(team);
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        
        var res = await _placeCaptureManager.Create(place, team);
        Assert.IsTrue(res.Succeeded);

        var exists = await _placeCaptureManager.Exists(place, team);
        Assert.IsTrue(exists);
    }
}