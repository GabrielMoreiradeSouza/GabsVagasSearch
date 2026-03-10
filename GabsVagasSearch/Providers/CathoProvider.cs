namespace GabsVagasSearch.Providers;

using GabsVagasSearch.DTOs;
using GabsVagasSearch.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CathoProvider : IJobProvider
{
    public string ProviderName => "Catho";

    public async Task<IEnumerable<Job>> SearchAsync(JobSearchQueryDto query)
    {
        // Simulate an API call with delay
        await Task.Delay(Random.Shared.Next(200, 600));

        var jobs = new List<Job>();
        
        // Mock generation
        for (int i = 0; i < 3; i++)
        {
            jobs.Add(new Job
            {
                Title = $"{query.Keyword ?? "Engenheiro de Software"} Pleno",
                Company = $"Consultoria TI {i}",
                Location = query.Location ?? "Remoto",
                Remote = query.Remote ?? true,
                Salary = "A combinar",
                Source = ProviderName,
                Url = $"https://catho.com.br/vagas/{Guid.NewGuid()}",
                Description = "Buscamos profissional engajado.",
                PostedDate = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 5))
            });
        }

        return jobs;
    }
}
