using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reference")]
public sealed class ReferenceController(ReferenceService service) : ControllerBase
{
    [HttpGet("engines")]
    public async Task<ActionResult<IReadOnlyList<EngineResponse>>> Engines() =>
        Ok(await service.GetEnginesAsync(UserContext.Get(User)));

    [HttpGet("technicians")]
    public async Task<ActionResult<IReadOnlyList<TechnicianResponse>>> Technicians() =>
        Ok(await service.GetTechniciansAsync(UserContext.Get(User)));
}
