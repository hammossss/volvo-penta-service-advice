using System.ComponentModel.DataAnnotations;

namespace ServiceAdvice.Api.Contracts;

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password);

public sealed record CreateAdviceRequest(
    [Range(1, int.MaxValue)] int EngineId,
    [Required] string AdviceType,
    [Required] string Priority,
    [Required] DateOnly DueDate,
    [Required, MinLength(10), MaxLength(1000)] string Description);

public sealed record AssignRequest([Range(1, int.MaxValue)] int TechnicianId);
public sealed record ReturnAdviceRequest([Required, MinLength(3), MaxLength(500)] string Comment);

public sealed record FeedbackRequest(
    [Required] string Outcome,
    [Required, MinLength(3), MaxLength(1000)] string ActionTaken,
    [Range(1, 1440)] int WorkMinutes);
