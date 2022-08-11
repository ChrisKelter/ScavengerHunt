using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Schnitzel.Data;

namespace Test.Configuration;

/// <summary>
/// Creates instance of the server given in <typeparamref name="TEntryPoint"/> startup file.
/// With this instance Selenium can interact with.
/// </summary>
/// <typeparam name="TEntryPoint">Type of the Startup.cs of which the TestServer should be created.</typeparam>
public class SeleniumWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint> where TEntryPoint : class
{
    private IHost? _host;

    public string ServerAddress
    {
        get
        {
            EnsureServer();
            return ClientOptions.BaseAddress.ToString();
        }
    }

    public override IServiceProvider Services
    {
        get
        {
            EnsureServer();
            return _host!.Services!;
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseTestServer();
        builder.UseContentRoot(Util.TestPath());
        Console.WriteLine(Util.TestPath());


        //builder.ConfigureKestrel();
        
        builder.ConfigureTestServices(services =>
            {
                // remove the existing context configuration
                var descriptor = services.SingleOrDefault(d =>
                    d.ServiceType == typeof(DbContextOptions<SchnitzelDbContext>));
                if (descriptor is not null)
                    services.Remove(descriptor);

                // database context
                services.AddDbContext<SchnitzelDbContext>(
                    options =>
                    {
                        // const string connectionString = "Server=(localdb)\\mssqllocaldb;Database=ZAA-Test;Trusted_Connection=True;MultipleActiveResultSets=true";
                        // options.UseSqlServer(connectionString);
                        options.UseInMemoryDatabase("SchnitzelTestDB");
                        //options.UseSqlite("Data Source=dscpDB-test.db");
                    });

                // INSERT TEST DATA
                using var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                using var db = scopedServices.GetRequiredService<SchnitzelDbContext>();

                var logger = scopedServices.GetRequiredService<ILogger<SeleniumWebApplicationFactory<TEntryPoint>>>();
                try
                {
                    //TestDbInitializer.Initialize(scopedServices).Wait();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred seeding the " +
                                        "database with test messages. Error: {Message}", ex.Message);
                }
            });

        builder.UseUrls("https://127.0.0.1:7275");
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Create the host for TestServer now before we
        // modify the builder to use Kestrel instead.
        var testHost = builder.Build();

        // Modify the host builder to use Kestrel instead
        // of TestServer so we can listen on a real address.
        builder.ConfigureWebHost((p) => p.UseKestrel());

        // Create and start the Kestrel server before the test server,
        // otherwise due to the way the deferred host builder works
        // for minimal hosting, the server will not get "initialized
        // enough" for the address it is listening on to be available.
        _host = builder.Build();
        TestContext.Error.WriteLine("Starting host");
        _host.Start();
        TestContext.Error.WriteLine("Started host");

        // Extract the selected dynamic port out of the Kestrel server
        // and assign it onto the client options for convenience so it
        // "just works" as otherwise it'll be the default http://localhost
        // URL, which won't route to the Kestrel-hosted HTTP server.
        var server = _host.Services.GetRequiredService<IServer>();
        var addresses = server.Features.Get<IServerAddressesFeature>();

        ClientOptions.BaseAddress = addresses!.Addresses
            .Select((p) => new Uri(p))
            .Last();

        // Return the host that uses TestServer, rather than the real one.
        // Otherwise the internals will complain about the host's server
        // not being an instance of the concrete type TestServer.
        testHost.Start();
        return testHost;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if(_host is null) return;
        try
        {
            TestContext.Error.WriteLine("Stopping host");
            _host?.StopAsync().Wait();
            TestContext.Error.WriteLine("Disposing host");
            _host?.Dispose();
            TestContext.Error.WriteLine("Disposing done");
            _host = null;
        }
        catch(Exception e)
        {
            TestContext.Error.WriteLine(e.StackTrace);
        }
    }

    private void EnsureServer()
    {
        // This forces WebApplicationFactory to bootstrap the server
        using var _ = CreateDefaultClient();
    }
    
    
}