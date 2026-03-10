namespace GabsVagasSearch.Controllers;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobSearchService _jobSearchService;

    public JobsController(IJobSearchService jobSearchService)
    {
        _jobSearchService = jobSearchService;
    }

    [HttpGet("search")]
    public async Task<ActionResult<PaginatedListDto<JobResponseDto>>> SearchJobs([FromQuery] JobSearchQueryDto query)
    {
        if (query.Page <= 0) query.Page = 1;
        if (query.PageSize <= 0 || query.PageSize > 100) query.PageSize = 20;

        var result = await _jobSearchService.SearchJobsAsync(query);

        return Ok(result);
    }
}
