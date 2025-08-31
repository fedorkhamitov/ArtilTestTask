using EntitiesApp.Application.Models.Filters;

namespace EntitiesApp.Application.Models;

public class BookQueryParameters
{
    public PaginationParameters Pagination { get; set; } = new();
    public BookFilters Filters { get; set; } = new();
    public BookSorting Sorting { get; set; } = new();
}