using Microsoft.EntityFrameworkCore;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Data;
using ServiceAdvice.Api.Domain;

namespace ServiceAdvice.Api.Services;

public sealed class AdviceService(AppDbContext db)
{
    private static readonly string[] AdviceTypes = ["Kontroll", "Byte", "Justering"];
    private static readonly string[] Priorities = ["Låg", "Medel", "Hög"];
    private static readonly string[] Outcomes = ["Fel bekräftat", "Inget fel hittat", "Kunde inte utföra"];

    public async Task<IReadOnlyList<AdviceResponse>> GetAllAsync(CurrentUser user)
    {
        var query = FullQuery();
        query = user.Role switch
        {
            Roles.Analyst => query,
            Roles.DealerManager => query.Where(x => x.Engine!.DealerId == user.DealerId),
            Roles.Technician => query.Where(x => x.Engine!.DealerId == user.DealerId &&
                (x.AssignedTechnicianId == user.Id || x.Status == AdviceStatuses.Sent)),
            _ => throw new ApiException(StatusCodes.Status403Forbidden, "Du saknar behörighet.")
        };

        return await query.OrderBy(x => x.DueDate).Select(x => Map(x)).ToListAsync();
    }

    public async Task<AdviceResponse> GetOneAsync(int id, CurrentUser user)
    {
        var advice = (await GetAllAsync(user)).SingleOrDefault(x => x.Id == id);
        return advice ?? throw new ApiException(StatusCodes.Status404NotFound, "Rådet finns inte.");
    }

    public async Task<AdviceResponse> CreateAsync(CreateAdviceRequest request, CurrentUser user)
    {
        RequireRole(user, Roles.Analyst);
        ValidateChoice(request.AdviceType, AdviceTypes, "Ogiltig typ av råd.");
        ValidateChoice(request.Priority, Priorities, "Ogiltig prioritet.");
        var engine = await db.Engines.FindAsync(request.EngineId)
            ?? throw new ApiException(StatusCodes.Status404NotFound, "Motorn finns inte.");
        var advice = new Domain.ServiceAdvice
        {
            EngineId = engine.Id,
            AdviceType = request.AdviceType,
            Priority = request.Priority,
            DueDate = CalculateDueDate(request.Priority),
            Description = request.Description.Trim(),
            Status = AdviceStatuses.Sent,
            CreatedByUserId = user.Id
        };
        db.ServiceAdvices.Add(advice);
        await db.SaveChangesAsync();
        return await GetByIdAsync(advice.Id);
    }

    public async Task<AdviceResponse> AssignAsync(int id, AssignRequest request, CurrentUser user)
    {
        RequireRole(user, Roles.DealerManager);
        var advice = await GetForDealerAsync(id, user.DealerId);
        if (advice.Status is AdviceStatuses.Reported or AdviceStatuses.Closed or AdviceStatuses.Recalled)
            throw new ApiException(StatusCodes.Status400BadRequest, "Rådet kan inte tilldelas i detta läge.");

        var technician = await db.Users.SingleOrDefaultAsync(x => x.Id == request.TechnicianId);
        if (technician is null || technician.Role != Roles.Technician || technician.DealerId != user.DealerId)
            throw new ApiException(StatusCodes.Status403Forbidden, "Teknikern tillhör inte din återförsäljare.");

        advice.AssignedTechnicianId = technician.Id;
        advice.Status = AdviceStatuses.Assigned;
        advice.ReturnComment = null;
        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<AdviceResponse> ReturnAsync(int id, ReturnAdviceRequest request, CurrentUser user)
    {
        RequireRole(user, Roles.DealerManager);
        var advice = await GetForDealerAsync(id, user.DealerId);
        if (advice.Status is AdviceStatuses.Reported or AdviceStatuses.Closed or AdviceStatuses.Recalled)
            throw new ApiException(StatusCodes.Status400BadRequest, "Rådet kan inte skickas tillbaka i detta läge.");

        advice.AssignedTechnicianId = null;
        advice.Status = AdviceStatuses.Sent;
        advice.ReturnComment = request.Comment.Trim();
        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<AdviceResponse> ReportAsync(int id, FeedbackRequest request, CurrentUser user)
    {
        RequireRole(user, Roles.Technician);
        ValidateChoice(request.Outcome, Outcomes, "Ogiltigt utfall.");
        var advice = await db.ServiceAdvices.Include(x => x.Engine).Include(x => x.Feedback)
            .SingleOrDefaultAsync(x => x.Id == id)
            ?? throw new ApiException(StatusCodes.Status404NotFound, "Rådet finns inte.");
        if (advice.Engine!.DealerId != user.DealerId)
            throw new ApiException(StatusCodes.Status404NotFound, "Rådet finns inte.");
        if (advice.AssignedTechnicianId != user.Id)
            throw new ApiException(StatusCodes.Status403Forbidden, "Endast tilldelad tekniker får rapportera.");
        if (advice.Status != AdviceStatuses.Assigned || advice.Feedback is not null)
            throw new ApiException(StatusCodes.Status400BadRequest, "Rådet kan inte rapporteras i detta läge.");

        advice.Feedback = new Feedback
        {
            Outcome = request.Outcome,
            ActionTaken = request.ActionTaken.Trim(),
            WorkMinutes = request.WorkMinutes
        };
        advice.Status = AdviceStatuses.Reported;
        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<AdviceResponse> CloseAsync(int id, CurrentUser user)
    {
        RequireRole(user, Roles.Analyst);
        var advice = await db.ServiceAdvices.SingleOrDefaultAsync(x => x.Id == id)
            ?? throw new ApiException(StatusCodes.Status404NotFound, "Rådet finns inte.");
        if (advice.Status != AdviceStatuses.Reported)
            throw new ApiException(StatusCodes.Status400BadRequest, "Endast rapporterade råd kan avslutas.");
        advice.Status = AdviceStatuses.Closed;
        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<AdviceResponse> RecallAsync(int id, CurrentUser user)
    {
        RequireRole(user, Roles.Analyst);
        var advice = await db.ServiceAdvices.SingleOrDefaultAsync(x => x.Id == id)
            ?? throw new ApiException(StatusCodes.Status404NotFound, "Rådet finns inte.");
        if (advice.Status != AdviceStatuses.Sent || advice.AssignedTechnicianId is not null)
            throw new ApiException(StatusCodes.Status400BadRequest, "Endast ett otilldelat råd kan återkallas.");
        advice.Status = AdviceStatuses.Recalled;
        await db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<StatsResponse> GetStatsAsync(CurrentUser user)
    {
        RequireRole(user, Roles.Analyst);
        var advice = await db.ServiceAdvices.Include(x => x.Feedback).ToListAsync();
        var answered = advice.Count(x => x.Feedback is not null);
        var accuracy = AdviceTypes.Select(type =>
        {
            var replies = advice.Where(x => x.AdviceType == type && x.Feedback is not null).ToList();
            var confirmed = replies.Count(x => x.Feedback!.Outcome == "Fel bekräftat");
            return new AccuracyResponse(type, confirmed, replies.Count,
                replies.Count == 0 ? 0 : Math.Round(confirmed * 100d / replies.Count, 1));
        }).ToList();
        return new StatsResponse(advice.Count, answered,
            advice.Count == 0 ? 0 : Math.Round(answered * 100d / advice.Count, 1), accuracy);
    }

    private IQueryable<Domain.ServiceAdvice> FullQuery() => db.ServiceAdvices
        .AsNoTracking()
        .Include(x => x.Engine!).ThenInclude(x => x.Dealer)
        .Include(x => x.AssignedTechnician)
        .Include(x => x.CreatedByUser)
        .Include(x => x.Feedback);

    private async Task<Domain.ServiceAdvice> GetForDealerAsync(int id, int? dealerId)
    {
        var advice = await db.ServiceAdvices.Include(x => x.Engine).SingleOrDefaultAsync(x => x.Id == id);
        if (advice is null || advice.Engine!.DealerId != dealerId)
            throw new ApiException(StatusCodes.Status404NotFound, "Rådet finns inte.");
        return advice;
    }

    private async Task<AdviceResponse> GetByIdAsync(int id)
    {
        var advice = await FullQuery().SingleAsync(x => x.Id == id);
        return Map(advice);
    }

    private static AdviceResponse Map(Domain.ServiceAdvice x) => new(
        x.Id, x.EngineId, x.Engine!.SerialNumber, x.Engine.Segment, x.Engine.DealerId, x.Engine.Dealer!.Name,
        x.AdviceType, x.Priority, x.DueDate, x.Description, x.Status,
        x.CreatedByUserId, x.CreatedByUser!.Name,
        x.AssignedTechnicianId, x.AssignedTechnician?.Name, x.ReturnComment, x.CreatedAt,
        x.DueDate < DateOnly.FromDateTime(DateTime.Today) &&
            x.Status is AdviceStatuses.Sent or AdviceStatuses.Assigned,
        x.Feedback is null ? null : new FeedbackResponse(x.Feedback.Outcome, x.Feedback.ActionTaken,
            x.Feedback.WorkMinutes, x.Feedback.ReportedAt));

    private static void RequireRole(CurrentUser user, string role)
    {
        if (user.Role != role) throw new ApiException(StatusCodes.Status403Forbidden, "Du saknar behörighet.");
    }

    private static void ValidateChoice(string value, string[] allowed, string message)
    {
        if (!allowed.Contains(value)) throw new ApiException(StatusCodes.Status400BadRequest, message);
    }

    private static DateOnly CalculateDueDate(string priority)
    {
        var days = priority switch
        {
            "Hög" => 3,
            "Medel" => 14,
            "Låg" => 30,
            _ => throw new ApiException(StatusCodes.Status400BadRequest, "Ogiltig prioritet.")
        };
        return DateOnly.FromDateTime(DateTime.Today.AddDays(days));
    }
}
