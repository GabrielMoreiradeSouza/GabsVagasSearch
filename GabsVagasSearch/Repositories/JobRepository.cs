namespace GabsVagasSearch.Repositories;

using GabsVagasSearch.Database;
using GabsVagasSearch.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class JobRepository : IJobRepository
{
    private readonly ApplicationDbContext _context;

    public JobRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task SaveJobsAsync(IEnumerable<Job> jobs)
    {
        if (jobs == null || !jobs.Any()) return;

        // In a real scenario, you'd probably use an Upsert/Merge extension or check individually 
        // to avoid duplicate keys since we have a unique index, but for simplicity here we just insert what we can
        // and catch/ignore unique constraint exceptions, or filter first.
        
        var existingTitles = await _context.Jobs
            .Where(j => jobs.Select(newJ => newJ.Title).Contains(j.Title))
            .ToListAsync();

        var newJobs = new List<Job>();
        foreach(var job in jobs)
        {
            var exists = existingTitles.Any(e => e.Title == job.Title && e.Company == job.Company && e.Source == job.Source);
            if (!exists)
            {
                newJobs.Add(job);
            }
        }

        if (newJobs.Any())
        {
            await _context.Jobs.AddRangeAsync(newJobs);
            await _context.SaveChangesAsync();
        }
    }

    public async Task LogSearchAsync(SearchLog log)
    {
        await _context.SearchLogs.AddAsync(log);
        await _context.SaveChangesAsync();
    }
}
