using CSharpFunctionalExtensions;
using EntitiesApp.Application.Models;
using EntitiesApp.Application.Models.Filters;
using EntitiesApp.Domain.Common;
using EntitiesApp.Domain.Entities;

namespace EntitiesApp.Application.Interfaces;

/// <summary>
/// Сервис для управления коллекцией книг с поддержкой CRUD операций, поиска и экспорта
/// </summary>
public interface IBookService
{
    /// <summary>
    /// Получает книгу по уникальному идентификатору
    /// </summary>
    /// <param name="id">Уникальный идентификатор книги</param>
    /// <returns>Результат операции с книгой или ошибкой, если книга не найдена или ID некорректен</returns>
    Task<Result<Book?, Error>> GetBookByIdAsync(Guid id);
    
    /// <summary>
    /// Получает список книг с применением фильтрации, сортировки и пагинации
    /// </summary>
    /// <param name="parameters">Параметры запроса, включающие пагинацию, фильтры и сортировку</param>
    /// <returns>Результат операции с данными книг и общим количеством найденных записей</returns>
    Task<Result<BookQueryResult, Error>> GetBooksAsync(BookQueryParameters parameters);
    
    /// <summary>
    /// Экспортирует список книг в CSV формат с применением фильтров и сортировки
    /// </summary>
    /// <param name="parameters">Параметры запроса для фильтрации и сортировки данных</param>
    /// <returns>Результат операции с массивом байтов CSV файла или ошибкой</returns>
    Task<Result<byte[], Error>> ExportToCsvAsync(BookQueryParameters parameters);
    
    /// <summary>
    /// Получает общее количество книг с применением фильтров
    /// </summary>
    /// <param name="filters">Фильтры для отбора книг</param>
    /// <returns>Результат операции с количеством найденных книг</returns>
    Task<Result<long, Error>> GetBooksCountAsync(BookFilters filters);
    
    /// <summary>
    /// Создает новую книгу с валидацией данных и бизнес-правил
    /// </summary>
    /// <param name="book">Данные создаваемой книги</param>
    /// <returns>Результат операции с созданной книгой или ошибкой валидации</returns>
    Task<Result<Book, Error>> CreateBookAsync(Book book);
    
    /// <summary>
    /// Обновляет существующую книгу с валидацией данных и бизнес-правил
    /// </summary>
    /// <param name="id">Уникальный идентификатор обновляемой книги</param>
    /// <param name="book">Новые данные книги</param>
    /// <returns>Результат операции с обновленной книгой или ошибкой, если книга не найдена</returns>
    Task<Result<Book?, Error>> UpdateBookAsync(Guid id, Book book);
    
    /// <summary>
    /// Удаляет книгу по уникальному идентификатору
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой книги</param>
    /// <returns>Результат операции с флагом успешности удаления или ошибкой</returns>
    Task<Result<bool, Error>> DeleteBookAsync(Guid id);

}