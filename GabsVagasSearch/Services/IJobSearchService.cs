namespace GabsVagasSearch.Services;

using GabsVagasSearch.DTOs;
using System.Threading.Tasks;

public interface IJobSearchService
{
    Task<PaginatedListDto<JobResponseDto>> SearchJobsAsync(JobSearchQueryDto query);
}
