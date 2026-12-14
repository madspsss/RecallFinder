using Microsoft.AspNetCore.Mvc.Rendering;

namespace RecallFinder.Models;

// Holds the search filters and the results for the search page
public class NoticeSearchViewModel
{
    public const int MaxResults = 50;

    public string? Keyword { get; set; }
    public int? RecallClass { get; set; }
    public string? ProductCode { get; set; }

    public List<SelectListItem> ProductCodeOptions { get; set; } = new();
    public List<Notice> Results { get; set; } = new();
    public int TotalMatches { get; set; }
    public bool HasSearched { get; set; }
}
