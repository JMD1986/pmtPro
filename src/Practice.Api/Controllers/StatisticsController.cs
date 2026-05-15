using Microsoft.AspNetCore.Mvc;
using Practice.Api.Dtos;
using Practice.Api.Services;

namespace Practice.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController(IAppStatisticsService statistics) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<StatisticsSummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await statistics.GetSummaryAsync(cancellationToken);
        return Ok(summary);
    }
}
