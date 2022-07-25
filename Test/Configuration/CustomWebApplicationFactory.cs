using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Schnitzel.Data;
using Test.Authentication;

namespace Test.Configuration
{
    public class CustomWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint> where TEntryPoint : class
    {
        private readonly List<string> _roles = new();
        private readonly string? _username;
        private TestClaimsProvider? _testClaimsProvider;

        public CustomWebApplicationFactory()
        {
        }

        public CustomWebApplicationFactory(string username, List<string> roles)
        {
            _username = username;
            _roles = roles;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                if (_username is not null)
                {
                    _testClaimsProvider = TestClaimsProvider.WithRoles(_roles, _username);
                    services.AddScoped<TestClaimsProvider>(_ => _testClaimsProvider);
                    
                    services.AddAuthentication(x =>
                    {
                        x.DefaultAuthenticateScheme = TestAuthHandler.DefaultScheme;
                        x.DefaultScheme = TestAuthHandler.DefaultScheme;
                    }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                        TestAuthHandler.DefaultScheme, options => { });
                }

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
                    });

                // INSERT TEST DATA
                using var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var scopedServices = scope.ServiceProvider;
                using var db = scopedServices.GetRequiredService<SchnitzelDbContext>();

                var logger = scopedServices.GetRequiredService<ILogger<CustomWebApplicationFactory<TEntryPoint>>>();
                db.Database.EnsureDeleted();
                db.Database.EnsureCreated();
                try
                {
                    TestDbInitializer.Initialize(scopedServices).Wait();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred seeding the " +
                                        "database with test messages. Error: {Message}", ex.Message);
                }
            });
            base.ConfigureWebHost(builder);
        }

        public HttpClient CreateClientWithAuthentication()
        {
            var client = CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Test");
            return client;
        }

        public HttpClient CreateClientWithoutAuthentication()
        {
            return CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                BaseAddress = new Uri("https://localhost")
            });
        }
    }
}