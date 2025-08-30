namespace EntitiesApp.Application.Models;

public record BookSorting
{
    public BookSortField SortBy { get; init; } = BookSortField.Title;
    public SortDirection Direction { get; init; } = SortDirection.Ascending;
}