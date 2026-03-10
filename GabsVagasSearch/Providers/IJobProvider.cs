namespace GabsVagasSearch.Providers;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IJobProvider
{
    string ProviderName { get; }
    Task<IEnumerable<Job>> SearchAsync(JobSearchQueryDto query);
}
