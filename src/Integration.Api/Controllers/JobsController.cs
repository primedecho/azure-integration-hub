using Integration.Application.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace Integration.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public sealed class JobsController : ControllerBase
{
    private readonly IIntegrationJobService _jobService;

    public JobsController(IIntegrationJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IntegrationJobDto>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _jobService.ListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IntegrationJobDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _jobService.GetAsync(id, cancellationToken));
    }

    [HttpPost("product-sync")]
    public async Task<ActionResult<IntegrationJobDto>> EnqueueProductSync(
        [FromBody] CreateProductSyncRequest? request,
        CancellationToken cancellationToken)
    {
        var job = await _jobService.EnqueueProductSyncAsync(request?.ConnectorName, cancellationToken);
        return AcceptedAtAction(nameof(Get), new { id = job.Id }, job);
    }
}
