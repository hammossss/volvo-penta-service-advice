namespace ServiceAdvice.Api.Domain;

public static class Roles
{
    public const string Analyst = "Analytiker";
    public const string DealerManager = "Återförsäljarchef";
    public const string Technician = "Tekniker";
}

public static class AdviceStatuses
{
    public const string Sent = "Skickat";
    public const string Assigned = "Tilldelat";
    public const string Reported = "Rapporterat";
    public const string Closed = "Avslutat";
    public const string Recalled = "Återkallat";
}

public sealed class Dealer
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Engine> Engines { get; set; } = [];
    public List<AppUser> Users { get; set; } = [];
}

public sealed class Engine
{
    public int Id { get; set; }
    public required string SerialNumber { get; set; }
    public required string Segment { get; set; }
    public int DealerId { get; set; }
    public Dealer? Dealer { get; set; }
    public List<ServiceAdvice> ServiceAdvices { get; set; } = [];
}

public sealed class AppUser
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Role { get; set; }
    public int? DealerId { get; set; }
    public Dealer? Dealer { get; set; }
}

public sealed class ServiceAdvice
{
    public int Id { get; set; }
    public int EngineId { get; set; }
    public Engine? Engine { get; set; }
    public required string AdviceType { get; set; }
    public required string Priority { get; set; }
    public DateOnly DueDate { get; set; }
    public required string Description { get; set; }
    public string Status { get; set; } = AdviceStatuses.Sent;
    public int CreatedByUserId { get; set; }
    public AppUser? CreatedByUser { get; set; }
    public int? AssignedTechnicianId { get; set; }
    public AppUser? AssignedTechnician { get; set; }
    public string? ReturnComment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Feedback? Feedback { get; set; }
}

public sealed class Feedback
{
    public int Id { get; set; }
    public int ServiceAdviceId { get; set; }
    public ServiceAdvice? ServiceAdvice { get; set; }
    public required string Outcome { get; set; }
    public required string ActionTaken { get; set; }
    public int WorkMinutes { get; set; }
    public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
}
