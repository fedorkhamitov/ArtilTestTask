using EntitiesApp.Application.Dtos;

namespace EntitiesApp.Application.Models;

public class BookQueryResult
{
    public IEnumerable<BookDto> Books { get; set; } = new List<BookDto>();
    public long TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}