using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceAdvice.Api.Data;
using ServiceAdvice.Api.Domain;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"service-advice-tests-{Guid.NewGuid():N}.db");

    public ApiFactory()
    {
        Environment.SetEnvironmentVariable("Jwt__Key", "INTEGRATION_TEST_KEY_NOT_A_REAL_SECRET_123456789");
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", $"Data Source={_databasePath}");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["Jwt:Key"] = "INTEGRATION_TEST_KEY_NOT_A_REAL_SECRET_123456789" }));
    }

    public void Seed()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        var passwords = scope.ServiceProvider.GetRequiredService<PasswordService>();
        db.Dealers.AddRange(new Dealer { Id = 1, Name = "Dealer 1" }, new Dealer { Id = 2, Name = "Dealer 2" });
        db.Engines.AddRange(
            new Engine { Id = 1, SerialNumber = "MOTOR-1", Segment = "Fritidsbåt", DealerId = 1 },
            new Engine { Id = 2, SerialNumber = "MOTOR-2", Segment = "Yrkesbåt", DealerId = 2 });
        db.Users.AddRange(
            new AppUser { Id = 1, Name = "Anna", Email = "analytiker@test.se", PasswordHash = passwords.Hash("Demo123!"), Role = Roles.Analyst },
            new AppUser { Id = 2, Name = "Cecilia", Email = "chef@test.se", PasswordHash = passwords.Hash("Demo123!"), Role = Roles.DealerManager, DealerId = 1 },
            new AppUser { Id = 3, Name = "Tobias", Email = "tekniker@test.se", PasswordHash = passwords.Hash("Demo123!"), Role = Roles.Technician, DealerId = 1 },
            new AppUser { Id = 4, Name = "Kalle", Email = "kalle@test.se", PasswordHash = passwords.Hash("Demo123!"), Role = Roles.Technician, DealerId = 2 });
        db.ServiceAdvices.AddRange(
            new ServiceAdvice.Api.Domain.ServiceAdvice { Id = 1, EngineId = 1, AdviceType = "Kontroll", Priority = "Hög", DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)), Description = "Kontrollera temperaturgivaren.", CreatedByUserId = 1, AssignedTechnicianId = 3, Status = AdviceStatuses.Assigned },
            new ServiceAdvice.Api.Domain.ServiceAdvice { Id = 2, EngineId = 2, AdviceType = "Byte", Priority = "Medel", DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)), Description = "Byt filtret på motorn.", CreatedByUserId = 1, AssignedTechnicianId = 4, Status = AdviceStatuses.Assigned });
        db.SaveChanges();
    }
}
