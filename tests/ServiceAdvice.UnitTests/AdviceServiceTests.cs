using Microsoft.EntityFrameworkCore;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Data;
using ServiceAdvice.Api.Domain;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.UnitTests;

public sealed class AdviceServiceTests
{
    [Fact]
    public async Task Analyst_CanCreateValidAdvice()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        var result = await service.CreateAsync(new CreateAdviceRequest(1, "Kontroll", "Hög",
            "Kontrollera temperaturen i motordatan."), Analyst());

        Assert.Equal(AdviceStatuses.Sent, result.Status);
        Assert.Equal("MOTOR-1", result.EngineSerialNumber);
    }

    [Fact]
    public async Task Create_RejectsUnknownAdviceType()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        var exception = await Assert.ThrowsAsync<ApiException>(() => service.CreateAsync(
            new CreateAdviceRequest(1, "Reparation", "Hög", "En giltig lång beskrivning."), Analyst()));
        Assert.Equal(400, exception.StatusCode);
    }

    [Fact]
    public async Task Create_CalculatesDueDateFromPriority()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        var result = await service.CreateAsync(
            new CreateAdviceRequest(1, "Kontroll", "Hög", "En giltig lång beskrivning."), Analyst());
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today.AddDays(3)), result.DueDate);
    }

    [Fact]
    public async Task Manager_OnlySeesOwnDealerAdvice()
    {
        await using var db = CreateDb();
        var result = await new AdviceService(db).GetAllAsync(Manager());
        Assert.Single(result);
        Assert.All(result, x => Assert.Equal(1, x.DealerId));
    }

    [Fact]
    public async Task Manager_CanAssignTechnicianFromOwnDealer()
    {
        await using var db = CreateDb();
        var result = await new AdviceService(db).AssignAsync(1, new AssignRequest(3), Manager());
        Assert.Equal(AdviceStatuses.Assigned, result.Status);
        Assert.Equal(3, result.AssignedTechnicianId);
    }

    [Fact]
    public async Task Manager_CannotAssignTechnicianFromAnotherDealer()
    {
        await using var db = CreateDb();
        var exception = await Assert.ThrowsAsync<ApiException>(() =>
            new AdviceService(db).AssignAsync(1, new AssignRequest(4), Manager()));
        Assert.Equal(403, exception.StatusCode);
    }

    [Fact]
    public async Task Manager_CannotOpenAnotherDealersAdvice()
    {
        await using var db = CreateDb();
        var exception = await Assert.ThrowsAsync<ApiException>(() =>
            new AdviceService(db).AssignAsync(2, new AssignRequest(3), Manager()));
        Assert.Equal(404, exception.StatusCode);
    }

    [Fact]
    public async Task AssignedTechnician_CanReportFeedback()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        await service.AssignAsync(1, new AssignRequest(3), Manager());
        var result = await service.ReportAsync(1,
            new FeedbackRequest("Fel bekräftat", "Bytte den trasiga sensorn.", 45), Technician());
        Assert.Equal(AdviceStatuses.Reported, result.Status);
        Assert.Equal("Fel bekräftat", result.Feedback!.Outcome);
    }

    [Fact]
    public async Task OtherTechnician_CannotReportFeedback()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        await service.AssignAsync(1, new AssignRequest(3), Manager());
        var exception = await Assert.ThrowsAsync<ApiException>(() => service.ReportAsync(1,
            new FeedbackRequest("Inget fel hittat", "Kontrollerade hela motorn.", 20), new CurrentUser(5, Roles.Technician, 1)));
        Assert.Equal(403, exception.StatusCode);
    }

    [Fact]
    public async Task Analyst_CanCloseReportedAdvice()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        await service.AssignAsync(1, new AssignRequest(3), Manager());
        await service.ReportAsync(1, new FeedbackRequest("Inget fel hittat", "Kontrollerade motorn noggrant.", 20), Technician());
        var result = await service.CloseAsync(1, Analyst());
        Assert.Equal(AdviceStatuses.Closed, result.Status);
    }

    [Fact]
    public async Task Analyst_CannotCloseUnreportedAdvice()
    {
        await using var db = CreateDb();
        var exception = await Assert.ThrowsAsync<ApiException>(() => new AdviceService(db).CloseAsync(1, Analyst()));
        Assert.Equal(400, exception.StatusCode);
    }

    [Fact]
    public async Task Analyst_CanRecallUnassignedAdvice()
    {
        await using var db = CreateDb();
        var result = await new AdviceService(db).RecallAsync(1, Analyst());
        Assert.Equal(AdviceStatuses.Recalled, result.Status);
    }

    [Fact]
    public async Task Analyst_CannotRecallAssignedAdvice()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        await service.AssignAsync(1, new AssignRequest(3), Manager());
        var exception = await Assert.ThrowsAsync<ApiException>(() => service.RecallAsync(1, Analyst()));
        Assert.Equal(400, exception.StatusCode);
    }

    [Fact]
    public async Task Manager_CannotAssignRecalledAdvice()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        await service.RecallAsync(1, Analyst());
        var exception = await Assert.ThrowsAsync<ApiException>(() =>
            service.AssignAsync(1, new AssignRequest(3), Manager()));
        Assert.Equal(400, exception.StatusCode);
    }

    [Fact]
    public async Task Statistics_CalculateResponseRateAndAccuracy()
    {
        await using var db = CreateDb();
        var service = new AdviceService(db);
        await service.AssignAsync(1, new AssignRequest(3), Manager());
        await service.ReportAsync(1, new FeedbackRequest("Fel bekräftat", "Bytte en givare i motorn.", 25), Technician());
        var result = await service.GetStatsAsync(Analyst());
        Assert.Equal(50, result.ResponseRate);
        Assert.Equal(100, result.Accuracy.Single(x => x.AdviceType == "Kontroll").Percent);
    }

    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new AppDbContext(options);
        db.Dealers.AddRange(new Dealer { Id = 1, Name = "Dealer 1" }, new Dealer { Id = 2, Name = "Dealer 2" });
        db.Engines.AddRange(
            new Engine { Id = 1, SerialNumber = "MOTOR-1", Segment = "Fritidsbåt", DealerId = 1 },
            new Engine { Id = 2, SerialNumber = "MOTOR-2", Segment = "Yrkesbåt", DealerId = 2 });
        db.Users.AddRange(
            new AppUser { Id = 1, Name = "Analytiker", Email = "a@test.se", PasswordHash = "hash", Role = Roles.Analyst },
            new AppUser { Id = 2, Name = "Chef", Email = "c@test.se", PasswordHash = "hash", Role = Roles.DealerManager, DealerId = 1 },
            new AppUser { Id = 3, Name = "Tekniker", Email = "t@test.se", PasswordHash = "hash", Role = Roles.Technician, DealerId = 1 },
            new AppUser { Id = 4, Name = "Annan tekniker", Email = "other@test.se", PasswordHash = "hash", Role = Roles.Technician, DealerId = 2 },
            new AppUser { Id = 5, Name = "Kollega", Email = "colleague@test.se", PasswordHash = "hash", Role = Roles.Technician, DealerId = 1 });
        db.ServiceAdvices.AddRange(
            new ServiceAdvice.Api.Domain.ServiceAdvice { Id = 1, EngineId = 1, AdviceType = "Kontroll", Priority = "Hög", DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)), Description = "Kontrollera temperaturgivaren.", CreatedByUserId = 1 },
            new ServiceAdvice.Api.Domain.ServiceAdvice { Id = 2, EngineId = 2, AdviceType = "Byte", Priority = "Medel", DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(3)), Description = "Byt filtret på motorn.", CreatedByUserId = 1 });
        db.SaveChanges();
        return db;
    }

    private static CurrentUser Analyst() => new(1, Roles.Analyst, null);
    private static CurrentUser Manager() => new(2, Roles.DealerManager, 1);
    private static CurrentUser Technician() => new(3, Roles.Technician, 1);
}
