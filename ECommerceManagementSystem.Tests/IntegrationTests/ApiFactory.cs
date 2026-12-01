using ECommerceManagementSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.MsSql;
using Xunit;

namespace ECommerceManagementSystem.Tests.IntegrationTests
{
    public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly MsSqlContainer _dbContainer = new MsSqlBuilder().Build();
        public const string TestSecretKey = "MySuperSecureAndRandomKeyThatLooksJustAwesomeAndNeedsToBeVeryVeryLong!!!!!!VeryVeryLooooooooong!!!!!";
        public const string TestIssuer = "ECommerceManagementSystemApp";
        public const string TestAudience = "Consumers";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services => 
            {
                // Remove the existing DataContext registration
                services.RemoveAll<DbContextOptions<DataContext>>();

                // Register DataContext pointing to the Testcontainer SQL Server
                services.AddDbContext<DataContext>(options => 
                    options.UseSqlServer(_dbContainer.GetConnectionString()));

                //services.AddAuthentication(defaultScheme: "TestScheme")
                //.AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                  //  "TestScheme", options => { });
            });

            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Override appsettings.json values used by the API's AddJwtBearer(...) setup
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = TestSecretKey,
                    ["Jwt:Issuer"] = TestIssuer,
                    ["Jwt:Audience"] = TestAudience
                });
            });
        }

        public async ValueTask InitializeAsync()
        {
            await _dbContainer.StartAsync();

            // Apply EF Core migrations to the fresh test database
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetService<DataContext>();
            await db.Database.MigrateAsync();
        }

        public new async Task DisposeAsync() => await _dbContainer.DisposeAsync();
    }
}
