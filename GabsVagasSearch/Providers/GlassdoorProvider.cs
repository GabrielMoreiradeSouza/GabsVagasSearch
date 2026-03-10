namespace GabsVagasSearch.Providers;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class GlassdoorProvider : IJobProvider
{
    public string ProviderName => "Glassdoor";

    public async Task<IEnumerable<Job>> SearchAsync(JobSearchQueryDto query)
    {
        // Simulate an API call with delay
        await Task.Delay(Random.Shared.Next(500, 1000));

        var jobs = new List<Job>();
        
        // Mock generation
        for (int i = 0; i < 3; i++)
        {
            jobs.Add(new Job
            {
                Title = $"Senior {query.Keyword ?? "Developer"}",
                Company = $"Startup Global {i}",
                Location = query.Location ?? "Remoto",
                Remote = true,
                Salary = "$3000 USD - $5000 USD",
                Source = ProviderName,
                Url = $"https://glassdoor.com/job/{Guid.NewGuid()}",
                Description = "Trabalho remoto para o exterior.",
                PostedDate = DateTime.UtcNow.AddMinutes(-Random.Shared.Next(10, 1000))
            });
        }

        return jobs;
    }
}
