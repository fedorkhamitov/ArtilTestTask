using System.Text;
using EntitiesApp.Application.Interfaces;
using EntitiesApp.Application.Models;
using EntitiesApp.Domain.Entities;
using EntitiesApp.Domain.Common;
using CSharpFunctionalExtensions;
using EntitiesApp.Application.Dtos;
using EntitiesApp.Application.Models.Filters;

namespace EntitiesApp.Application.Services;

public class BookService(IBookRepository bookRepository) : IBookService
{
    private readonly IBookRepository _bookRepository= bookRepository;

    public async Task<Result<Book?, Error>> GetBookByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsInvalid("Id cannot be empty");
        }

        return await _bookRepository.GetByIdAsync(id);
    }

    public async Task<Result<BookQueryResult, Error>> GetBooksAsync(BookQueryParameters parameters)
    {
        // Валидация каждого компонента отдельно
        var paginationValidation = ValidatePagination(parameters.Pagination);
        if (paginationValidation.IsFailure)
        {
            return paginationValidation.Error;
        }

        var filtersValidation = ValidateFilters(parameters.Filters);
        if (filtersValidation.IsFailure)
        {
            return filtersValidation.Error;
        }

        var result = await _bookRepository.GetPagedAsync(
            parameters.Pagination, 
            parameters.Filters, 
            parameters.Sorting);
        
        if (result.IsFailure)
        {
            return result.Error;
        }

        var (books, totalCount) = result.Value;
        var bookDtos = MapToDtos(books);

        return new BookQueryResult
        {
            Books = bookDtos,
            TotalCount = totalCount,
            Page = parameters.Pagination.Page,
            PageSize = parameters.Pagination.PageSize
        };
    }

    public async Task<Result<byte[], Error>> ExportToCsvAsync(BookQueryParameters parameters)
    {
        var filtersValidation = ValidateFilters(parameters.Filters);
        if (filtersValidation.IsFailure)
        {
            return filtersValidation.Error;
        }

        var result = await _bookRepository.GetAllForExportAsync(parameters.Filters, parameters.Sorting);
        
        if (result.IsFailure)
        {
            return result.Error;
        }

        var books = result.Value;
        var csv = GenerateCsv(books);
        
        return Encoding.UTF8.GetBytes(csv);
    }

    public async Task<Result<long, Error>> GetBooksCountAsync(BookFilters filters)
    {
        var filtersValidation = ValidateFilters(filters);
        if (filtersValidation.IsFailure)
        {
            return filtersValidation.Error;
        }

        return await _bookRepository.GetCountAsync(filters);
    }

    public async Task<Result<Book, Error>> CreateBookAsync(Book book)
    {
        var validationResult = ValidateBook(book);
        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        // Дополнительные бизнес-правила
        if (book.Year < 1000 || book.Year > DateTime.Now.Year + 1)
        {
            return Errors.General.ValueIsInvalid("Year must be between 1000 and next year");
        }

        if (!IsValidISBN(book.ISBN))
        {
            return Errors.General.ValueIsInvalid("ISBN format is invalid");
        }

        return await _bookRepository.CreateAsync(book);
    }

    public async Task<Result<Book?, Error>> UpdateBookAsync(Guid id, Book book)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsInvalid("Id cannot be empty");
        }

        var validationResult = ValidateBook(book);
        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        // Дополнительные бизнес-правила
        if (book.Year < 1000 || book.Year > DateTime.Now.Year + 1)
        {
            return Errors.General.ValueIsInvalid("Year must be between 1000 and next year");
        }

        if (!IsValidISBN(book.ISBN))
        {
            return Errors.General.ValueIsInvalid("ISBN format is invalid");
        }

        return await _bookRepository.UpdateAsync(id, book);
    }

    public async Task<Result<bool, Error>> DeleteBookAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Errors.General.ValueIsInvalid("Id cannot be empty");
        }

        return await _bookRepository.DeleteAsync(id);
    }

    #region Private Methods

    /// <summary>
    /// Валидирует параметры пагинации согласно бизнес-ограничениям (макс. 100 записей на страницу)
    /// </summary>
    /// <param name="pagination">Параметры пагинации для проверки</param>
    /// <returns>Результат валидации с валидными параметрами или ошибкой</returns>
    private static Result<PaginationParameters, Error> ValidatePagination(PaginationParameters pagination)
    {
        if (pagination.Page <= 0)
        {
            return Errors.General.ValueIsInvalid("Page must be greater than 0");
        }

        if (pagination.PageSize <= 0 || pagination.PageSize > 100)
        {
            return Errors.General.ValueIsInvalid("Page size must be between 1 and 100");
        }

        return pagination;
    }

    /// <summary>
    /// Валидирует фильтры для поиска книг
    /// </summary>
    /// <param name="filters">Фильтры для проверки</param>
    /// <returns>Результат валидации с валидными фильтрами или ошибкой</returns>
    private static Result<BookFilters, Error> ValidateFilters(BookFilters filters)
    {
        if (filters is { YearFrom: not null, YearTo: not null } && 
            filters.YearFrom > filters.YearTo)
        {
            return Errors.General.ValueIsInvalid("YearFrom cannot be greater than YearTo");
        }

        if (filters.YearFrom is < 1)
        {
            return Errors.General.ValueIsInvalid("YearFrom must be greater than 0");
        }

        if (filters.YearTo.HasValue && filters.YearTo > DateTime.Now.Year + 10)
        {
            return Errors.General.ValueIsInvalid($"YearTo cannot be greater than {DateTime.Now.Year + 10}");
        }

        return filters;
    }

    /// <summary>
    /// Выполняет комплексную валидацию данных книги согласно бизнес-правилам
    /// </summary>
    /// <param name="book">Книга для валидации</param>
    /// <returns>Результат валидации с валидной книгой или ошибкой</returns>
    private static Result<Book, Error> ValidateBook(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
        {
            return Errors.General.ValueIsRequired("Title");
        }

        if (book.Title.Length > 500)
        {
            return Errors.General.ValueIsInvalid("Title cannot exceed 500 characters");
        }

        if (string.IsNullOrWhiteSpace(book.Author))
        {
            return Errors.General.ValueIsRequired("Author");
        }

        if (book.Author.Length > 200)
        {
            return Errors.General.ValueIsInvalid("Author cannot exceed 200 characters");
        }

        if (string.IsNullOrWhiteSpace(book.PublishingHouse))
        {
            return Errors.General.ValueIsRequired("Publishing house");
        }

        if (string.IsNullOrWhiteSpace(book.Genre))
        {
            return Errors.General.ValueIsRequired("Genre");
        }

        if (string.IsNullOrWhiteSpace(book.ISBN))
        {
            return Errors.General.ValueIsRequired("ISBN");
        }

        return book;
    }

    /// <summary>
    /// Проверяет корректность формата ISBN-10 и ISBN-13 согласно международным стандартам
    /// </summary>
    /// <param name="isbn">ISBN для проверки</param>
    /// <returns>true для корректных ISBN-10 и ISBN-13 (978/979 префиксы)</returns>
    private static bool IsValidISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        // Убираем дефисы и пробелы
        var cleanIsbn = isbn.Replace("-", "").Replace(" ", "");

        // Проверяем формат ISBN-13 или ISBN-10
        return (cleanIsbn.Length == 13 && cleanIsbn.StartsWith("978")) ||
               (cleanIsbn.Length == 13 && cleanIsbn.StartsWith("979")) ||
               cleanIsbn.Length == 10;
    }

    /// <summary>
    /// Преобразует коллекцию сущностей книг в DTO для передачи клиенту
    /// </summary>
    /// <param name="books">Коллекция сущностей книг</param>
    /// <returns>Коллекция DTO книг</returns>
    private static IEnumerable<BookDto> MapToDtos(IEnumerable<Book> books)
    {
        return books.Select(book => new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            PublishingHouse = book.PublishingHouse,
            Year = book.Year,
            ISBN = book.ISBN
        });
    }

    /// <summary>
    /// Генерирует CSV содержимое из коллекции книг
    /// </summary>
    /// <param name="books">Коллекция книг для экспорта</param>
    /// <returns>Строка в CSV формате с заголовками и данными книг</returns>
    private static string GenerateCsv(IEnumerable<Book> books)
    {
        var csv = new StringBuilder();
        
        // Заголовки
        csv.AppendLine("Id,Title,Author,Genre,PublishingHouse,Year,ISBN");

        // Данные
        foreach (var book in books)
        {
            csv.AppendLine($"\"{book.Id}\",\"{EscapeCsvValue(book.Title)}\",\"{EscapeCsvValue(book.Author)}\",\"{EscapeCsvValue(book.Genre)}\",\"{EscapeCsvValue(book.PublishingHouse)}\",{book.Year},\"{EscapeCsvValue(book.ISBN)}\"");
        }

        return csv.ToString();
    }

    /// <summary>
    /// Экранирует специальные символы в значении для корректного отображения в CSV
    /// </summary>
    /// <param name="value">Строковое значение для экранирования</param>
    /// <returns>Экранированная строка, безопасная для использования в CSV</returns>
    private static string EscapeCsvValue(string value)
    {
        return string.IsNullOrEmpty(value) ? string.Empty : value.Replace("\"", "\"\"");
    }

    #endregion
}
