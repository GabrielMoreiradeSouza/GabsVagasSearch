namespace GabsVagasSearch.Services;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Models;
using GabsVagasSearch.Providers;
using GabsVagasSearch.Repositories;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

public class JobSearchService : IJobSearchService
{
    private readonly IEnumerable<IJobProvider> _providers;
    private readonly IJobRepository _jobRepository;
    private readonly IMemoryCache _cache;

    public JobSearchService(IEnumerable<IJobProvider> providers, IJobRepository jobRepository, IMemoryCache cache)
    {
        _providers = providers;
        _jobRepository = jobRepository;
        _cache = cache;
    }

    public async Task<PaginatedListDto<JobResponseDto>> SearchJobsAsync(JobSearchQueryDto query)
    {
        var stopwatch = Stopwatch.StartNew();

        // 1. Check cache using a precise key based on query parameters
        var cacheKey = GenerateCacheKey(query);
        if (_cache.TryGetValue(cacheKey, out List<Job> cachedJobs))
        {
            stopwatch.Stop();
            await LogSearchAsync(query, cachedJobs.Count, stopwatch.ElapsedMilliseconds);
            return ToPaginatedDto(cachedJobs, query);
        }

        // 2. Fetch from multiple providers in parallel
        var tasks = _providers.Select(p => p.SearchAsync(query));
        var results = await Task.WhenAll(tasks);

        // 3. Aggregate results
        var allJobs = results.SelectMany(r => r).ToList();

        // 4. Remove duplicates (Same Title, Company and Location)
        var uniqueJobs = allJobs
            .GroupBy(j => new { j.Title, j.Company, j.Location })
            .Select(g => g.First())
            .ToList();

        // Optional: Save jobs to the database in background without awaiting or awaiting it properly.
        // We'll await it properly so it doesn't cause disposed context issues.
        await _jobRepository.SaveJobsAsync(uniqueJobs);

        // 5. Store in Cache for 10 minutes
        _cache.Set(cacheKey, uniqueJobs, TimeSpan.FromMinutes(10));

        stopwatch.Stop();
        await LogSearchAsync(query, uniqueJobs.Count, stopwatch.ElapsedMilliseconds);

        // 6. Return paginated
        return ToPaginatedDto(uniqueJobs, query);
    }

    private string GenerateCacheKey(JobSearchQueryDto q)
    {
        return $"jobs_{q.Keyword}_{q.Location}_{q.Remote}_{q.SalaryMin}_{q.SalaryMax}";
    }

    private PaginatedListDto<JobResponseDto> ToPaginatedDto(List<Job> jobs, JobSearchQueryDto query)
    {
        var totalCount = jobs.Count;
        
        var pagedJobs = jobs
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(j => new JobResponseDto
            {
                Id = j.Id,
                Title = j.Title,
                Company = j.Company,
                Location = j.Location,
                Salary = j.Salary,
                Remote = j.Remote,
                Source = j.Source,
                Url = j.Url,
                Description = j.Description,
                PostedDate = j.PostedDate
            })
            .ToList();

        return new PaginatedListDto<JobResponseDto>(pagedJobs, totalCount, query.Page, query.PageSize);
    }

    private async Task LogSearchAsync(JobSearchQueryDto query, int count, long elapsedMs)
    {
        var log = new SearchLog
        {
            Keyword = query.Keyword,
            Location = query.Location,
            ResultCount = count,
            ExecutionTimeMs = elapsedMs,
            Timestamp = DateTime.UtcNow
        };

        await _jobRepository.LogSearchAsync(log);
    }
}
