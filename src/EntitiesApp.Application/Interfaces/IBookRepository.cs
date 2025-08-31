using EntitiesApp.Application.Models;
using EntitiesApp.Domain.Entities;
using EntitiesApp.Domain.Common;
using CSharpFunctionalExtensions;
using EntitiesApp.Application.Models.Filters;

namespace EntitiesApp.Application.Interfaces;

public interface IBookRepository
{
    Task<Result<Book?, Error>> GetByIdAsync(Guid id);

    Task<Result<(IEnumerable<Book> Books, long TotalCount), Error>> GetPagedAsync(
        PaginationParameters pagination,
        BookFilters filters,
        BookSorting sorting);

    Task<Result<IEnumerable<Book>, Error>> GetAllForExportAsync(
        BookFilters filters,
        BookSorting sorting);

    Task<Result<long, Error>> GetCountAsync(BookFilters filters);

    Task<Result<Book, Error>> CreateAsync(Book book);
    Task<Result<Book?, Error>> UpdateAsync(Guid id, Book book);
    Task<Result<bool, Error>> DeleteAsync(Guid id);
}