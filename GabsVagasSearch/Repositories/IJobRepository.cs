namespace GabsVagasSearch.Repositories;

using GabsVagasSearch.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IJobRepository
{
    Task SaveJobsAsync(IEnumerable<Job> jobs);
    Task LogSearchAsync(SearchLog log);
}
