using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.MsSql;
using WebApi.DB.Entity;
using Xunit;

namespace Tests.ApplicationLayer.Integration;

public sealed class SqlServerWebApplicationFactory
    : WebApplicationFactory<Program>,
        IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder(
        "mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04"
    )
        .WithPassword("StrongPassword123!")
        .WithDatabase("DotnetDddTest")
        .Build();

    public async Task InitializeAsync()
    {
        await _sqlServer.StartAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration(
            (_, configuration) =>
            {
                configuration.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:SqlServer"] = _sqlServer.GetConnectionString(),
                        ["Jwt:Key"] = "integration-test-secret-key-32-bytes-long",
                    }
                );
            }
        );
        builder.ConfigureServices(
            services =>
            {
                services.RemoveAll<AppDbContext>();
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options =>
                    options.UseSqlServer(_sqlServer.GetConnectionString())
                );

                using var serviceProvider = services.BuildServiceProvider();
                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
            }
        );
    }

    public new async Task DisposeAsync()
    {
        Dispose();
        await _sqlServer.DisposeAsync();
    }
}
