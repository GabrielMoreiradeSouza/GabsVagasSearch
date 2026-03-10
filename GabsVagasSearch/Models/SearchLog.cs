namespace GabsVagasSearch.Models;

public class SearchLog
{
    public int Id { get; set; }
    public string? Keyword { get; set; }
    public string? Location { get; set; }
    public DateTime Timestamp { get; set; }
    public int ResultCount { get; set; }
    public long ExecutionTimeMs { get; set; }
}
