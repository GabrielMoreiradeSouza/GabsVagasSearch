namespace GabsVagasSearch.Providers;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class InfoJobsProvider : IJobProvider
{
    public string ProviderName => "InfoJobs";

    public async Task<IEnumerable<Job>> SearchAsync(JobSearchQueryDto query)
    {
        // Simulate an API call with delay
        await Task.Delay(Random.Shared.Next(400, 900));

        var jobs = new List<Job>();
        
        // Mock generation
        for (int i = 0; i < 4; i++)
        {
            jobs.Add(new Job
            {
                Title = $"Analista {query.Keyword ?? "Sistemas"}",
                Company = $"Corporação ABC {i}",
                Location = query.Location ?? "Campinas, SP",
                Remote = query.Remote ?? false,
                Salary = "R$ 6.000",
                Source = ProviderName,
                Url = $"https://infojobs.com.br/vaga/{Guid.NewGuid()}",
                Description = "Atuação presencial/híbrida em sistemas corporativos.",
                PostedDate = DateTime.UtcNow.AddHours(-Random.Shared.Next(1, 48))
            });
        }

        return jobs;
    }
}
