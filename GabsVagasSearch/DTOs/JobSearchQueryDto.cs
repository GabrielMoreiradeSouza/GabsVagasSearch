namespace GabsVagasSearch.DTOs;

public class JobSearchQueryDto
{
    public string? Keyword { get; set; }
    public string? Location { get; set; }
    public bool? Remote { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
