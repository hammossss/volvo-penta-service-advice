using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAdvice.Api.Contracts;
using ServiceAdvice.Api.Domain;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/service-advices")]
public sealed class ServiceAdvicesController(AdviceService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdviceResponse>>> GetAll() =>
        Ok(await service.GetAllAsync(UserContext.Get(User)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdviceResponse>> GetOne(int id) =>
        Ok(await service.GetOneAsync(id, UserContext.Get(User)));

    [Authorize(Roles = Roles.Analyst)]
    [HttpPost]
    public async Task<ActionResult<AdviceResponse>> Create(CreateAdviceRequest request)
    {
        var result = await service.CreateAsync(request, UserContext.Get(User));
        return Created($"/api/service-advices/{result.Id}", result);
    }

    [Authorize(Roles = Roles.DealerManager)]
    [HttpPut("{id:int}/assign")]
    public async Task<ActionResult<AdviceResponse>> Assign(int id, AssignRequest request) =>
        Ok(await service.AssignAsync(id, request, UserContext.Get(User)));

    [Authorize(Roles = Roles.DealerManager)]
    [HttpPut("{id:int}/return")]
    public async Task<ActionResult<AdviceResponse>> Return(int id, ReturnAdviceRequest request) =>
        Ok(await service.ReturnAsync(id, request, UserContext.Get(User)));

    [Authorize(Roles = Roles.Technician)]
    [HttpPost("{id:int}/feedback")]
    public async Task<ActionResult<AdviceResponse>> Report(int id, FeedbackRequest request) =>
        Ok(await service.ReportAsync(id, request, UserContext.Get(User)));

    [Authorize(Roles = Roles.Analyst)]
    [HttpPut("{id:int}/close")]
    public async Task<ActionResult<AdviceResponse>> Close(int id) =>
        Ok(await service.CloseAsync(id, UserContext.Get(User)));

    [Authorize(Roles = Roles.Analyst)]
    [HttpPut("{id:int}/recall")]
    public async Task<ActionResult<AdviceResponse>> Recall(int id) =>
        Ok(await service.RecallAsync(id, UserContext.Get(User)));
}
