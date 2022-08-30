using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.impl;

namespace Test.Integration.Manager;

public class PlaceManagerTest : TestBase
{
    private IContextManager _contextManager = null!;
    private IPlaceManager _placeManager = null!;
    private ISubjectManager _subjectManager = null!;
    [SetUp]
    public void SetupManagerTest()
    {
        _contextManager = Scope.ServiceProvider.GetRequiredService<IContextManager>();
        _placeManager = Scope.ServiceProvider.GetRequiredService<IPlaceManager>();
        _subjectManager = Scope.ServiceProvider.GetRequiredService<ISubjectManager>();
    }

    [Test]
    public async Task InitTestData()
    {
        var places = await _contextManager.DbContext.Place.ToListAsync();
        var mathematik = await _subjectManager.Load("mathematik");
        var informatik = await _subjectManager.Load("informatik");
        var physik = await _subjectManager.Load("physik");
        var lehramt = await _subjectManager.Load("lehramt");
        
        Assert.NotNull(mathematik);
        Assert.NotNull(informatik);
        Assert.NotNull(physik);
        Assert.NotNull(lehramt);
        
        Assert.AreEqual(6, places.Count);

        foreach (var place in places)
        {
            if (place.Id == "place-01")
            {
                Assert.AreEqual("", place.Description);
                Assert.AreEqual("Place for all", place.Name);
                Assert.AreEqual(0, place.UniquePoints);
                Assert.AreEqual(null, place.Subject);
                Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
                Assert.AreEqual(new Coordinates(0.5,1.5), place.Coordinates);
            } 
            
            else if (place.Id == "place-02")
            {
                Assert.AreEqual("", place.Description);
                Assert.AreEqual("Place for all with unique points", place.Name);
                Assert.AreEqual(5, place.UniquePoints);
                Assert.AreEqual(null, place.Subject);
                Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
                Assert.AreEqual(new Coordinates(0.1,3.5), place.Coordinates);
            } 
            
            else if (place.Id == "place-03")
            {
                Assert.AreEqual("", place.Description);
                Assert.AreEqual("Place for Math", place.Name);
                Assert.AreEqual(0, place.UniquePoints);
                Assert.AreEqual(mathematik, place.Subject);
                Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
                Assert.AreEqual(null, place.Coordinates);
            } 
            
            else if (place.Id == "place-04")
            {
                Assert.AreEqual("", place.Description);
                Assert.AreEqual("Place for Informatik", place.Name);
                Assert.AreEqual(0, place.UniquePoints);
                Assert.AreEqual(informatik, place.Subject);
                Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
                Assert.AreEqual(null, place.Coordinates);
            } 
            
            else if (place.Id == "place-05")
            {
                Assert.AreEqual("", place.Description);
                Assert.AreEqual("Place for Physik", place.Name);
                Assert.AreEqual(0, place.UniquePoints);
                Assert.AreEqual(physik, place.Subject);
                Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
                Assert.AreEqual(null, place.Coordinates);
            } 
            
            
            else if (place.Id == "place-06")
            {
                Assert.AreEqual("", place.Description);
                Assert.AreEqual("Place for Lehramt", place.Name);
                Assert.AreEqual(0, place.UniquePoints);
                Assert.AreEqual(lehramt, place.Subject);
                Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
                Assert.AreEqual(null, place.Coordinates);
            } 
        }
    }

    [Test]
    public async Task LoadExists()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        Assert.AreEqual("place-01", place.Id);
        Assert.AreEqual("", place.Description);
        Assert.AreEqual("Place for all", place.Name);
        Assert.AreEqual(0, place.UniquePoints);
        Assert.AreEqual(null, place.Subject);
        Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
        Assert.AreEqual(new Coordinates( 0.5, 1.5), place.Coordinates);
    }

    [Test]
    public async Task LoadNotExists()
    {
        var place = await _placeManager.Load("place-not-exists");
        Assert.IsNull(place);
    }

    [Test]
    public async Task Create()
    {
        var mathematik = await _subjectManager.Load("mathematik");
        var place = new Place()
        {
            Name = "Place new",
            Description = "Test",
            Subject = mathematik,
            UniquePoints = 10,
            Coordinates = new Coordinates(1.1,1.3)
        };

        var exists = await _contextManager.DbContext.Place.AnyAsync(e => e.Name == place.Name);
        Assert.IsFalse(exists);

        var res = await _placeManager.Create(place);
        Assert.IsTrue(res.Succeeded);
        
        exists = await _contextManager.DbContext.Place.AnyAsync(e => e.Name == place.Name);
        Assert.IsTrue(exists);
        Assert.AreEqual("Test", place.Description);
        Assert.AreEqual("Place new", place.Name);
        Assert.AreEqual(10, place.UniquePoints);
        Assert.AreEqual(mathematik, place.Subject);
        Assert.IsTrue(place.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(place.UpdateObjectDateTime < DateTime.Now);
        Assert.AreEqual(new Coordinates(1.1,1.3), place.Coordinates);
    }

    [Test]
    public async Task Update()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        var mathematik = await _subjectManager.Load("mathematik");
        Assert.NotNull(mathematik);

        place.Description = "New Description";
        place.Name = "New Name";
        place.Subject = mathematik;
        place.UniquePoints = 4;
        place.Coordinates = new Coordinates(0.1,5.3);

        var res = await _placeManager.Update(place);
        Assert.IsTrue(res.Succeeded);

        var loadAfterUpdate = await _placeManager.Load("place-01");
        Assert.NotNull(loadAfterUpdate);
        Assert.AreEqual("New Description", loadAfterUpdate.Description);
        Assert.AreEqual("New Name", loadAfterUpdate.Name);
        Assert.AreEqual(mathematik, loadAfterUpdate.Subject);
        Assert.AreEqual(4, loadAfterUpdate.UniquePoints);
        Assert.AreEqual(new Coordinates(0.1,5.3), place.Coordinates);
    }

    [Test]
    public async Task UpdateNotExisting()
    {
        var place = new Place();
        var res = await _placeManager.Update(place);
        Assert.IsFalse(res.Succeeded);
    }

    [Test]
    public async Task Remove()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        var res = await _placeManager.Remove(place);
        Assert.IsTrue(res.Succeeded);
        place = await _placeManager.Load("place-01");
        Assert.IsNull(place);
    }
    
    [Test]
    public async Task RemoveNotExists()
    {
        var place = new Place();
        var res = await _placeManager.Remove(place);
        Assert.IsFalse(res.Succeeded);
    }

    [Test]
    public async Task TestLoadSubject()
    {
        var place = await _placeManager.Load("place-01");
        Assert.NotNull(place);
        Assert.Null(place.Subject);
        await _placeManager.LoadSubject(place);
        Assert.Null(place.Subject);
    }

    [Test]
    public async Task TestLoadSubjectExists()
    {
        var place = await _placeManager.Load("place-03");
        Assert.NotNull(place);
        await _placeManager.LoadSubject(place);
        Assert.NotNull(place.Subject);
        Assert.AreEqual("mathematik", place.Subject.Id);
        Assert.AreEqual("Mathematik", place.Subject.Name);
    }

}