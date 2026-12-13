using Microsoft.EntityFrameworkCore;
using ServiceAdvice.Api.Domain;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, PasswordService passwords)
    {
        await db.Database.MigrateAsync();
        if (await db.Users.AnyAsync()) return;

        var dealerOne = new Dealer { Name = "Demo Marinservice" };
        var dealerTwo = new Dealer { Name = "Kustmotor AB" };
        db.Dealers.AddRange(dealerOne, dealerTwo);
        await db.SaveChangesAsync();

        var engineOne = new Engine { SerialNumber = "DEMO-1001", Segment = "Fritidsbåt", DealerId = dealerOne.Id };
        var engineTwo = new Engine { SerialNumber = "DEMO-1002", Segment = "Yrkesbåt", DealerId = dealerOne.Id };
        var engineThree = new Engine { SerialNumber = "DEMO-2001", Segment = "Fritidsbåt", DealerId = dealerTwo.Id };
        db.Engines.AddRange(engineOne, engineTwo, engineThree);

        const string testPassword = "Demo123!";
        var analyst = new AppUser { Name = "Anna Analytiker", Email = "analytiker@demo.se", PasswordHash = passwords.Hash(testPassword), Role = Roles.Analyst };
        var manager = new AppUser { Name = "Cecilia Chef", Email = "chef@demo.se", PasswordHash = passwords.Hash(testPassword), Role = Roles.DealerManager, DealerId = dealerOne.Id };
        var technician = new AppUser { Name = "Tobias Tekniker", Email = "tekniker@demo.se", PasswordHash = passwords.Hash(testPassword), Role = Roles.Technician, DealerId = dealerOne.Id };
        var secondTechnician = new AppUser { Name = "Sara Tekniker", Email = "sara@demo.se", PasswordHash = passwords.Hash(testPassword), Role = Roles.Technician, DealerId = dealerOne.Id };
        var otherDealerTechnician = new AppUser { Name = "Kalle Tekniker", Email = "kalle@demo.se", PasswordHash = passwords.Hash(testPassword), Role = Roles.Technician, DealerId = dealerTwo.Id };
        db.Users.AddRange(analyst, manager, technician, secondTechnician, otherDealerTechnician);
        await db.SaveChangesAsync();

        db.ServiceAdvices.AddRange(
            new Domain.ServiceAdvice
            {
                EngineId = engineOne.Id, AdviceType = "Kontroll", Priority = "Hög",
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
                Description = "Motordata visar avvikande kylvätsketemperatur.",
                Status = AdviceStatuses.Assigned, CreatedByUserId = analyst.Id, AssignedTechnicianId = technician.Id
            },
            new Domain.ServiceAdvice
            {
                EngineId = engineTwo.Id, AdviceType = "Justering", Priority = "Medel",
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
                Description = "Kontrollera och justera tomgångsvarvet.",
                Status = AdviceStatuses.Sent, CreatedByUserId = analyst.Id
            });
        await db.SaveChangesAsync();
    }
}
