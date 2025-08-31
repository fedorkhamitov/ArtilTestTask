namespace EntitiesApp.Application.Models.Filters;

public record PaginationParameters
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}