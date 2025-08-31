using EntitiesApp.Domain.Entities;
using EntitiesApp.Domain.Common;
using EntitiesApp.Infrastructure.Configurations;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using CSharpFunctionalExtensions;
using EntitiesApp.Application.Interfaces;
using EntitiesApp.Application.Models.Filters;
using SortDirection = EntitiesApp.Application.Models.Filters.SortDirection;

namespace EntitiesApp.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly IMongoCollection<Book> _books;

    public BookRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _books = database.GetCollection<Book>(settings.Value.BooksCollectionName);
    }

    public async Task<Result<Book?, Error>> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsRequired("Id");
        }

        try
        {
            var book = await _books.Find(x => x.Id == id).FirstOrDefaultAsync();
            return book is null ? Errors.General.NotFound(id) : book;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<(IEnumerable<Book> Books, long TotalCount), Error>> GetPagedAsync(
        PaginationParameters pagination,
        BookFilters filters,
        BookSorting sorting)
    {
        try
        {
            var filter = BuildFilter(filters);
            var sort = BuildSort(sorting);

            var totalCount = await _books.CountDocumentsAsync(filter);
            var books = await _books
                .Find(filter)
                .Sort(sort)
                .Skip((pagination.Page - 1) * pagination.PageSize)
                .Limit(pagination.PageSize)
                .ToListAsync();

            return (books, totalCount);
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<Book>, Error>> GetAllForExportAsync(
        BookFilters filters,
        BookSorting sorting)
    {
        try
        {
            var filter = BuildFilter(filters);
            var sort = BuildSort(sorting);

            const int maxExportLimit = 50000;
            
            var books = await _books
                .Find(filter)
                .Sort(sort)
                .Limit(maxExportLimit)
                .ToListAsync();

            return books;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<long, Error>> GetCountAsync(BookFilters filters)
    {
        try
        {
            var filter = BuildFilter(filters);
            var count = await _books.CountDocumentsAsync(filter);
            return count;
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<Book, Error>> CreateAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
        {
            return Errors.General.ValueIsRequired("Title");
        }

        if (string.IsNullOrWhiteSpace(book.Author))
        {
            return Errors.General.ValueIsRequired("Author");
        }

        try
        {
            if (book.Id == Guid.Empty)
                book.Id = Guid.NewGuid();

            await _books.InsertOneAsync(book);
            return book;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return Errors.General.ValueIsAlreadyExists($"Book with ID '{book.Id}'");
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<Book?, Error>> UpdateAsync(Guid id, Book book)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsRequired("Id");
        }
        
        if (string.IsNullOrWhiteSpace(book.Title))
        {
            return Errors.General.ValueIsRequired("Title");
        }

        if (string.IsNullOrWhiteSpace(book.Author))
        {
            return Errors.General.ValueIsRequired("Author");
        }

        try
        {
            book.Id = id;
            var result = await _books.ReplaceOneAsync(x => x.Id == id, book);
            
            if (result.IsAcknowledged && result.ModifiedCount > 0)
            {
                return book;
            }
            
            return Errors.General.NotFound(id);
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    public async Task<Result<bool, Error>> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsInvalid("Id");
        }

        try
        {
            var result = await _books.DeleteOneAsync(x => x.Id == id);
            
            if (result.IsAcknowledged && result.DeletedCount > 0)
            {
                return true;
            }
            
            return Errors.General.NotFound(id);
        }
        catch (MongoConnectionException ex)
        {
            return Errors.Database.ConnectionProblem(ex.Message);
        }
        catch (Exception ex)
        {
            return Errors.Database.OperationFailed(ex.Message);
        }
    }

    private static FilterDefinition<Book> BuildFilter(BookFilters filters)
    {
        var filterBuilder = Builders<Book>.Filter;
        var mongoFilters = new List<FilterDefinition<Book>>();

        // Общий поиск по нескольким полям
        if (!string.IsNullOrEmpty(filters.SearchTerm))
        {
            var searchFilter = filterBuilder.Or(
                filterBuilder.Regex(x => x.Title, new MongoDB.Bson.BsonRegularExpression(filters.SearchTerm, "i")),
                filterBuilder.Regex(x => x.Author, new MongoDB.Bson.BsonRegularExpression(filters.SearchTerm, "i")),
                filterBuilder.Regex(x => x.PublishingHouse, new MongoDB.Bson.BsonRegularExpression(filters.SearchTerm, "i")),
                filterBuilder.Regex(x => x.ISBN, new MongoDB.Bson.BsonRegularExpression(filters.SearchTerm, "i"))
            );
            mongoFilters.Add(searchFilter);
        }

        // Конкретные фильтры
        if (!string.IsNullOrEmpty(filters.Author))
        {
            mongoFilters.Add(filterBuilder.Regex(x => x.Author, new MongoDB.Bson.BsonRegularExpression(filters.Author, "i")));
        }

        if (!string.IsNullOrEmpty(filters.Genre))
        {
            mongoFilters.Add(filterBuilder.Eq(x => x.Genre, filters.Genre));
        }

        if (!string.IsNullOrEmpty(filters.PublishingHouse))
        {
            mongoFilters.Add(filterBuilder.Regex(x => x.PublishingHouse, new MongoDB.Bson.BsonRegularExpression(filters.PublishingHouse, "i")));
        }

        if (filters.YearFrom.HasValue)
        {
            mongoFilters.Add(filterBuilder.Gte(x => x.Year, filters.YearFrom.Value));
        }

        if (filters.YearTo.HasValue)
        {
            mongoFilters.Add(filterBuilder.Lte(x => x.Year, filters.YearTo.Value));
        }

        return mongoFilters.Count > 0 ? filterBuilder.And(mongoFilters) : filterBuilder.Empty;
    }

    private static SortDefinition<Book> BuildSort(BookSorting sorting)
    {
        var sortBuilder = Builders<Book>.Sort;

        return sorting.SortBy switch
        {
            BookSortField.Title => sorting.Direction == SortDirection.Ascending 
                ? sortBuilder.Ascending(x => x.Title) 
                : sortBuilder.Descending(x => x.Title),
            BookSortField.Author => sorting.Direction == SortDirection.Ascending 
                ? sortBuilder.Ascending(x => x.Author) 
                : sortBuilder.Descending(x => x.Author),
            BookSortField.Genre => sorting.Direction == SortDirection.Ascending 
                ? sortBuilder.Ascending(x => x.Genre) 
                : sortBuilder.Descending(x => x.Genre),
            BookSortField.PublishingHouse => sorting.Direction == SortDirection.Ascending 
                ? sortBuilder.Ascending(x => x.PublishingHouse) 
                : sortBuilder.Descending(x => x.PublishingHouse),
            BookSortField.Year => sorting.Direction == SortDirection.Ascending 
                ? sortBuilder.Ascending(x => x.Year) 
                : sortBuilder.Descending(x => x.Year),
            _ => sortBuilder.Ascending(x => x.Title)
        };
    }
}
