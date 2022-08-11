using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Test.Integration.Manager;

public class SubjectManagerTest : TestBase
{
    private IContextManager _contextManager = null!;
    private ISubjectManager _subjectManager = null!;

    [SetUp]
    public void SetupManagerTest()
    {
        _contextManager = Scope.ServiceProvider.GetRequiredService<IContextManager>();
        _subjectManager = Scope.ServiceProvider.GetRequiredService<ISubjectManager>();
    }

    [Test]
    public async Task Initialize()
    {
        var subjects = await _contextManager.DbContext.Subject.ToListAsync();
        Assert.AreEqual(4,subjects.Count);
        foreach (var subject in subjects)
        {
            if (subject.Id == "mathematik")
            {
                Assert.AreEqual("Mathematik", subject.Name);
                Assert.AreEqual(1, subject.Places.Count);
                Assert.IsTrue(subject.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(subject.UpdateObjectDateTime < DateTime.Now);
            }
            else if (subject.Id == "informatik")
            {
                Assert.AreEqual("Informatik", subject.Name);
                Assert.AreEqual(1, subject.Places.Count);
                Assert.IsTrue(subject.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(subject.UpdateObjectDateTime < DateTime.Now);
            }
            else if (subject.Id == "physik")
            {
                Assert.AreEqual("Physik", subject.Name);
                Assert.AreEqual(1, subject.Places.Count);
                Assert.IsTrue(subject.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(subject.UpdateObjectDateTime < DateTime.Now);
            }
            else if (subject.Id == "lehrmat")
            {
                Assert.AreEqual("Lehramt", subject.Name);
                Assert.AreEqual(1, subject.Places.Count);
                Assert.IsTrue(subject.CreateObjectDateTime < DateTime.Now);
                Assert.IsTrue(subject.UpdateObjectDateTime < DateTime.Now);
            }
        }
    }

    [Test]
    public async Task LoadExists()
    {
        var subject = await _subjectManager.Load("mathematik");
        Assert.NotNull(subject);
        Assert.AreEqual("mathematik", subject.Id);
        Assert.AreEqual("Mathematik", subject.Name);
        Assert.AreEqual(1, subject.Places.Count);
        Assert.IsTrue(subject.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(subject.UpdateObjectDateTime < DateTime.Now);
    }

    [Test]
    public async Task LoadNotExists()
    {
        var subject = await _subjectManager.Load("test");
        Assert.IsNull(subject);
    }

    [Test]
    public async Task Create()
    {
        var subject = new Subject() { Name = "Test" };
        Assert.IsFalse(await _subjectManager.Exists(subject.Name));
        var res = await _subjectManager.Create(subject);
        Assert.IsTrue(res.Succeeded);

        var loaded = await _subjectManager.Load(subject.Id);
        Assert.NotNull(loaded);
        Assert.AreEqual(subject.Id,loaded.Id);
        Assert.AreEqual("Test", loaded.Name);
        Assert.AreEqual(0, loaded.Places.Count);
        Assert.IsTrue(loaded.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(loaded.UpdateObjectDateTime < DateTime.Now);
    }

    [Test]
    public async Task CreateExists()
    {
        var subject = new Subject() { Name = "Mathematik" };
        Assert.IsTrue(await _subjectManager.Exists(subject.Name));
        var res = await _subjectManager.Create(subject);
        Assert.IsFalse(res.Succeeded);
    }

    [Test]
    public async Task Update()
    {
        var mathematik = await _subjectManager.Load("mathematik");
        Assert.NotNull(mathematik);
        mathematik.Name = "Mathe";
        var res = await _subjectManager.Update(mathematik);
        Assert.IsTrue(res.Succeeded);
        
        var updated = await _subjectManager.Load("mathematik");
        Assert.NotNull(updated);
        Assert.AreEqual("Mathe", updated.Name);
    }

    [Test]
    public async Task UpdateNotExists()
    {
        var subject = new Subject() { Name = "Test" };
        var res = await _subjectManager.Update(subject);
        Assert.IsFalse(res.Succeeded);
        Assert.IsFalse(await _subjectManager.Exists(subject.Name));
    }

    [Test]
    public async Task ExistsTrue()
    {
        Assert.IsTrue(await _subjectManager.Exists("Mathematik"));
    }
    
    [Test]
    public async Task ExistsFalse()
    {
        Assert.IsFalse(await _subjectManager.Exists("test"));
    }

    [Test]
    public async Task Remove()
    {
        var subject = await _subjectManager.Load("mathematik");
        Assert.NotNull(subject);

        var res = await _subjectManager.Remove(subject);
        Assert.IsTrue(res.Succeeded);
        Assert.IsFalse(await _subjectManager.Exists("Mathematik"));
        
        // TODO check cascade delete
    }

    [Test]
    public async Task RemoveNotExists()
    {
        var subject = new Subject() { Name = "Test" };
        Assert.IsFalse(await _subjectManager.Exists(subject.Name));
        var res = await _subjectManager.Remove(subject);
        Assert.IsFalse(res.Succeeded);
    }
}