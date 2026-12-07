using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Domain;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Analyst)]
[Route("api/stats")]
public sealed class StatsController(AdviceService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StatsResponse>> Get() => Ok(await service.GetStatsAsync(UserContext.Get(User)));
}
