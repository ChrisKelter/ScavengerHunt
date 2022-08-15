using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel;
using Schnitzel.Manager;
using Test.Configuration;

namespace Test.Integration;

public abstract class TestBase
{
    protected IServiceScope Scope = null!;
    private readonly CustomWebApplicationFactory<Program> _factory;
    private IContextManager _contextManager = null!;

    protected TestBase()
    {
        _factory = new CustomWebApplicationFactory<Program>();
        CreateScopeAndContextManager();
    }

    protected TestBase(string username, List<string> roles)
    {
        _factory = new CustomWebApplicationFactory<Program>(username, roles);
        CreateScopeAndContextManager();
    }

    private void CreateScopeAndContextManager()
    {
        Scope = _factory.Services.CreateScope();
        _contextManager = Scope.ServiceProvider.GetRequiredService<IContextManager>();
    }

    [OneTimeTearDown]
    public void StopTestClass()
    {
        _factory.Dispose();
    }

    [SetUp]
    public virtual void SetupTest()
    {
        CreateScopeAndContextManager();
        // create a new database and initialize data foreach test
        _contextManager.DbContext.Database.EnsureCreated();
        try
        {
            TestDbInitializer.Initialize(Scope.ServiceProvider).Wait();
        }
        catch (Exception)
        {
            Console.Error.WriteLine("Failed to insert data for test");
            throw;
        }
    }

    [TearDown]
    public void TearDownTest()
    {
        // delete database after each test
        _contextManager.DbContext.Database.EnsureDeleted();
        Scope.Dispose();
    }
}