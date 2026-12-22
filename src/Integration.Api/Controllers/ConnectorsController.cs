using Integration.Application.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace Integration.Api.Controllers;

[ApiController]
[Route("api/connectors")]
public sealed class ConnectorsController : ControllerBase
{
    private readonly IIntegrationJobService _jobService;

    public ConnectorsController(IIntegrationJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ConnectorDto>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _jobService.ListConnectorsAsync(cancellationToken));
    }
}
