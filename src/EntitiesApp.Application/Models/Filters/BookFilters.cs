namespace EntitiesApp.Application.Models.Filters;

public record BookFilters
{
    public string? SearchTerm { get; init; }
    public string? Author { get; init; }
    public string? Genre { get; init; }
    public string? PublishingHouse { get; init; }
    public int? YearFrom { get; init; }
    public int? YearTo { get; init; }
}