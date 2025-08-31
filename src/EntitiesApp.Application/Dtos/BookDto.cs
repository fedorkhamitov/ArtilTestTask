namespace EntitiesApp.Application.Dtos;

public record BookDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public string PublishingHouse { get; init; } = string.Empty;
    public int Year { get; init; }
    public string ISBN { get; init; } = string.Empty;
}