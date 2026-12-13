namespace ServiceAdvice.Api.Contracts;

public sealed record UserResponse(int Id, string Name, string Email, string Role, int? DealerId, string? DealerName);
public sealed record LoginResponse(string Token, UserResponse User);
public sealed record EngineResponse(int Id, string SerialNumber, string Segment, int DealerId, string DealerName);
public sealed record TechnicianResponse(int Id, string Name, string Email);
public sealed record FeedbackResponse(string Outcome, string ActionTaken, int WorkMinutes, DateTime ReportedAt);

public sealed record AdviceResponse(
    int Id,
    int EngineId,
    string EngineSerialNumber,
    string EngineSegment,
    int DealerId,
    string DealerName,
    string AdviceType,
    string Priority,
    DateOnly DueDate,
    string Description,
    string Status,
    int CreatedByUserId,
    string CreatedByUserName,
    int? AssignedTechnicianId,
    string? AssignedTechnicianName,
    string? ReturnComment,
    DateTime CreatedAt,
    bool IsOverdue,
    FeedbackResponse? Feedback);

public sealed record AccuracyResponse(string AdviceType, int Confirmed, int Total, double Percent);
public sealed record StatsResponse(int Total, int Answered, double ResponseRate, IReadOnlyList<AccuracyResponse> Accuracy);
