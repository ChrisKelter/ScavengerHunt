using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Test.Integration.Manager;

public class PlacePointsManagerTest : TestBase
{
    private IContextManager _contextManager = null!;
    private IPlaceManager _placeManager = null!;
    private ISubjectManager _subjectManager = null!;
    private IPlacePointsManager _placePointsManager = null!;
    
    [SetUp]
    public void SetupManagerTest()
    {
        _contextManager = Scope.ServiceProvider.GetRequiredService<IContextManager>();
        _placeManager = Scope.ServiceProvider.GetRequiredService<IPlaceManager>();
        _subjectManager = Scope.ServiceProvider.GetRequiredService<ISubjectManager>();
        _placePointsManager = Scope.ServiceProvider.GetRequiredService<IPlacePointsManager>();
    }

    [Test]
    public async Task Create()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        Assert.IsFalse(await _placePointsManager.Exists(place));
        var res = await _placePointsManager.Create(place);
        Assert.IsTrue(res.Succeeded);

        var placePoints = await _contextManager.DbContext.PlacePoints.FirstOrDefaultAsync(e => e.Place.Id == place.Id);
        Assert.NotNull(placePoints);
        
        Assert.AreEqual(10, placePoints.Points);
        Assert.IsTrue(placePoints.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placePoints.UpdateObjectDateTime < DateTime.Now);
        Assert.AreEqual(place, placePoints.Place);
    }

    [Test]
    public async Task CreateUniquePoints()
    {
        var place = await _placeManager.Load("place-02");
        Assert.NotNull(place);
        Assert.IsFalse(await _placePointsManager.Exists(place));
        var res = await _placePointsManager.Create(place);
        Assert.IsFalse(res.Succeeded);
    }

    [Test]
    public async Task CreatePlaceExists()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        Assert.IsFalse(await _placePointsManager.Exists(place));
        var res = await _placePointsManager.Create(place);
        Assert.IsTrue(res.Succeeded);

        res = await _placePointsManager.Create(place);
        Assert.IsFalse(res.Succeeded);
    }

    [Test]
    public async Task Update()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        Assert.IsFalse(await _placePointsManager.Exists(place));
        var res = await _placePointsManager.Create(place);
        Assert.IsTrue(res.Succeeded);

        var placePoints = _contextManager.DbContext.PlacePoints.FirstOrDefault(e => e.Place.Id == place.Id);
        Assert.AreEqual(10, placePoints.Points);
        Assert.IsTrue(placePoints.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placePoints.UpdateObjectDateTime < DateTime.Now);
        Assert.AreEqual(place, placePoints.Place);


        res = await _placePointsManager.Update(placePoints);
        Assert.IsTrue(res.Succeeded);
        Assert.AreEqual(8, placePoints.Points);
        Assert.IsTrue(placePoints.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(placePoints.UpdateObjectDateTime < DateTime.Now);
        Assert.AreEqual(place, placePoints.Place);


        res = await _placePointsManager.Update(placePoints);
        Assert.IsTrue(res.Succeeded);
        Assert.AreEqual(6, placePoints.Points);
        
        
        res = await _placePointsManager.Update(placePoints);
        Assert.IsTrue(res.Succeeded);
        Assert.AreEqual(5, placePoints.Points);
        
        res = await _placePointsManager.Update(placePoints);
        Assert.IsTrue(res.Succeeded);
        Assert.AreEqual(5, placePoints.Points);
    }

    [Test]
    public async Task UpdateNotExist()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        var placePoints = new PlacePoints()
        {
            Place = place
        };
        
        var res = await _placePointsManager.Update(placePoints);
        Assert.IsFalse(res.Succeeded);
    }

    [Test]
    public async Task ExistsTrue()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        var res = await _placePointsManager.Create(place);
        Assert.IsTrue(res.Succeeded);
        
        Assert.IsTrue(await _placePointsManager.Exists(place));
    }
    
    [Test]
    public async Task ExistsFalse()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);

        Assert.IsFalse(await _placePointsManager.Exists(place));
    }
    
    
}