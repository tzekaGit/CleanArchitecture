namespace CleanArchitecture.Application.Common.Models;

sealed class ProblemDetails
{
    public int Status { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public Dictionary<string, object?> Extensions { get; init; } = [];
}
