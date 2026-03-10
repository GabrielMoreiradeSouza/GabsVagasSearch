namespace GabsVagasSearch.Providers;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LinkedInProvider : IJobProvider
{
    public string ProviderName => "LinkedIn";

    public async Task<IEnumerable<Job>> SearchAsync(JobSearchQueryDto query)
    {
        // Simulate an API call with delay
        await Task.Delay(Random.Shared.Next(300, 800));

        var jobs = new List<Job>();
        
        // Mock generation
        for (int i = 0; i < 5; i++)
        {
            jobs.Add(new Job
            {
                Title = $"{query.Keyword ?? "Desenvolvedor"} {i}",
                Company = $"Empresa Tech {i}",
                Location = query.Location ?? "São Paulo, SP",
                Remote = query.Remote ?? true,
                Salary = "R$ 8.000 - R$ 12.000",
                Source = ProviderName,
                Url = $"https://linkedin.com/jobs/view/{Guid.NewGuid()}",
                Description = "Descrição da vaga simulada vinda do LinkedIn.",
                PostedDate = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 10))
            });
        }

        return jobs;
    }
}
