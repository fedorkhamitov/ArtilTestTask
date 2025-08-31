namespace EntitiesApp.Application.Models;

/// <summary>
/// Ответ со списком жанров
/// </summary>
public record GenresResponse
{
    public List<string> Genres { get; init; } = [];
}