using Microsoft.EntityFrameworkCore;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Data;
using ServiceAdvice.Api.Domain;

namespace ServiceAdvice.Api.Services;

public sealed class ReferenceService(AppDbContext db)
{
    public async Task<IReadOnlyList<EngineResponse>> GetEnginesAsync(CurrentUser user)
    {
        var query = db.Engines.AsNoTracking().Include(x => x.Dealer).AsQueryable();
        if (user.Role != Roles.Analyst)
            query = query.Where(x => x.DealerId == user.DealerId);
        return await query.OrderBy(x => x.SerialNumber)
            .Select(x => new EngineResponse(x.Id, x.SerialNumber, x.Segment, x.DealerId, x.Dealer!.Name)).ToListAsync();
    }

    public async Task<IReadOnlyList<TechnicianResponse>> GetTechniciansAsync(CurrentUser user)
    {
        if (user.Role != Roles.DealerManager)
            throw new ApiException(StatusCodes.Status403Forbidden, "Endast återförsäljarchefen får se teknikerlistan.");
        return await db.Users.AsNoTracking()
            .Where(x => x.Role == Roles.Technician && x.DealerId == user.DealerId)
            .OrderBy(x => x.Name)
            .Select(x => new TechnicianResponse(x.Id, x.Name, x.Email)).ToListAsync();
    }
}
