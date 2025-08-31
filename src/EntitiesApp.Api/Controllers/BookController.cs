using EntitiesApp.Application.Interfaces;
using EntitiesApp.Application.Models;
using EntitiesApp.Application.Models.Filters;
using EntitiesApp.Application.Dtos;
using EntitiesApp.Domain.Entities;
using EntitiesApp.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace EntitiesApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService bookService) : ControllerBase
{
    private readonly IBookService _bookService = bookService;

    /// <summary>
    /// Получает список книг с поддержкой фильтрации, сортировки и пагинации
    /// </summary>
    /// <param name="parameters">Параметры запроса</param>
    /// <returns>Список книг с метаинформацией пагинации</returns>
    /// <remarks>
    /// ## Примеры запросов:
    /// 
    /// **Базовый запрос (первые 20 книг):**
    /// ```
    /// GET /api/books
    /// ```
    /// 
    /// **С пагинацией:**
    /// ```
    /// GET /api/books?pagination.page=2&amp;pagination.pageSize=10
    /// ```
    /// 
    /// **С фильтрацией:**
    /// ```
    /// GET /api/books?filters.author=Толстой&amp;filters.genre=Роман
    /// ```
    /// 
    /// **С поиском по всем полям:**
    /// ```
    /// GET /api/books?filters.searchTerm=война
    /// ```
    /// 
    /// **С диапазоном годов:**
    /// ```
    /// GET /api/books?filters.yearFrom=1800&amp;filters.yearTo=1900
    /// ```
    /// 
    /// **С сортировкой:**
    /// ```
    /// GET /api/books?sorting.sortBy=Year&amp;sorting.direction=Descending
    /// ```
    /// 
    /// **Комплексный запрос:**
    /// ```
    /// GET /api/books?pagination.page=1&amp;pagination.pageSize=20&amp;filters.author=Толстой&amp;sorting.sortBy=Year&amp;sorting.direction=Ascending
    /// ```
    /// 
    /// ## Параметры запроса:
    /// 
    /// ### Пагинация (pagination):
    /// - **page** (int): номер страницы, начиная с 1 (по умолчанию: 1)
    /// - **pageSize** (int): количество записей на странице от 1 до 100 (по умолчанию: 20)
    /// 
    /// ### Фильтры (filters):
    /// - **searchTerm** (string): поиск по названию, автору, издательству и ISBN
    /// - **author** (string): фильтр по автору (частичное совпадение, без учета регистра)
    /// - **genre** (string): фильтр по жанру (точное совпадение)
    /// - **publishingHouse** (string): фильтр по издательству (частичное совпадение)
    /// - **yearFrom** (int): минимальный год издания (включительно)
    /// - **yearTo** (int): максимальный год издания (включительно)
    /// 
    /// ### Сортировка (sorting):
    /// - **sortBy** (enum): поле для сортировки - Title, Author, Genre, PublishingHouse, Year, ISBN
    /// - **direction** (enum): направление сортировки - Ascending, Descending
    /// 
    /// ## HTTP заголовки ответа:
    /// - **X-Total-Count**: общее количество найденных записей
    /// - **X-Page**: текущая страница
    /// - **X-Page-Size**: размер страницы
    /// - **X-Total-Pages**: общее количество страниц
    /// 
    /// ## Пример успешного ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": {
    ///     "books": [
    ///       {
    ///         "id": "123e4567-e89b-12d3-a456-426614174000",
    ///         "title": "Война и мир",
    ///         "author": "Лев Толстой",
    ///         "genre": "Классическая литература",
    ///         "publishingHouse": "Эксмо",
    ///         "year": 1869,
    ///         "isbn": "978-5-04-123456-7"
    ///       }
    ///     ],
    ///     "totalCount": 150,
    ///     "page": 1,
    ///     "pageSize": 20,
    ///     "totalPages": 8
    ///   },
    ///   "message": "Books retrieved successfully"
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Список книг успешно получен</response>
    /// <response code="400">Ошибки валидации параметров:
    /// - page &lt;= 0
    /// - pageSize &lt;= 0 или &gt; 100
    /// - yearFrom &gt; yearTo
    /// - yearFrom &lt; 1
    /// - yearTo &gt; текущий_год + 10
    /// </response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<BookQueryResult>>> GetBooks([FromQuery] BookQueryParameters parameters)
    {
        var result = await _bookService.GetBooksAsync(parameters);
        
        if (result.IsFailure)
        {
            return BadRequest(new ApiResponse<BookQueryResult>(
                false, 
                null, 
                "Failed to retrieve books", 
                [result.Error.Message]));
        }

        var queryResult = result.Value;
        
        Response.Headers.Append("X-Total-Count", queryResult.TotalCount.ToString());
        Response.Headers.Append("X-Page", queryResult.Page.ToString());
        Response.Headers.Append("X-Page-Size", queryResult.PageSize.ToString());
        Response.Headers.Append("X-Total-Pages", queryResult.TotalPages.ToString());
        
        return Ok(new ApiResponse<BookQueryResult>(
            true, 
            queryResult, 
            "Books retrieved successfully"));
    }

    /// <summary>
    /// Получает конкретную книгу по её уникальному идентификатору
    /// </summary>
    /// <param name="id">Уникальный идентификатор книги в формате GUID</param>
    /// <returns>Данные книги</returns>
    /// <remarks>
    /// ## Пример запроса:
    /// ```
    /// GET /api/books/123e4567-e89b-12d3-a456-426614174000
    /// ```
    /// 
    /// ## Пример успешного ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": {
    ///     "id": "123e4567-e89b-12d3-a456-426614174000",
    ///     "title": "Война и мир",
    ///     "author": "Лев Толстой",
    ///     "genre": "Классическая литература",
    ///     "publishingHouse": "Эксмо",
    ///     "year": 1869,
    ///     "isbn": "978-5-04-123456-7"
    ///   },
    ///   "message": "Book retrieved successfully"
    /// }
    /// ```
    /// 
    /// ## Пример ответа при ошибке 404:
    /// ```
    /// {
    ///   "success": false,
    ///   "data": null,
    ///   "message": "Failed to retrieve book",
    ///   "errors": ["Record not found for id '123e4567-e89b-12d3-a456-426614174000'"]
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Книга найдена и возвращена</response>
    /// <response code="400">Некорректный формат ID (должен быть валидный GUID)</response>
    /// <response code="404">Книга с указанным ID не найдена</response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<Book>>> GetBook(Guid id)
    {
        var result = await _bookService.GetBookByIdAsync(id);

        if (!result.IsFailure)
            return Ok(new ApiResponse<Book>(
                true,
                result.Value,
                "Book retrieved successfully"));
        
        var response = new ApiResponse<Book>(
            false, 
            null, 
            "Failed to retrieve book", 
            [result.Error.Message]);

        return result.Error.Type == ErrorType.NotFound 
            ? NotFound(response)
            : BadRequest(response);

    }

    /// <summary>
    /// Создает новую книгу в системе
    /// </summary>
    /// <param name="createRequest">Данные новой книги</param>
    /// <returns>Созданная книга с присвоенным ID</returns>
    /// <remarks>
    /// ## Пример запроса:
    /// ```
    /// POST /api/books
    /// Content-Type: application/json
    /// 
    /// {
    ///   "title": "Война и мир",
    ///   "author": "Лев Толстой",
    ///   "genre": "Классическая литература",
    ///   "publishingHouse": "Эксмо",
    ///   "year": 1869,
    ///   "isbn": "978-5-04-123456-7"
    /// }
    /// ```
    /// 
    /// ## Требования к полям:
    /// - **title**: обязательное, максимум 500 символов
    /// - **author**: обязательное, максимум 200 символов
    /// - **genre**: обязательное поле
    /// - **publishingHouse**: обязательное поле
    /// - **year**: от 1000 до (текущий год + 1)
    /// - **isbn**: обязательное, формат ISBN-10 или ISBN-13
    /// 
    /// ## Валидация ISBN:
    /// - ISBN-10: 10 цифр
    /// - ISBN-13: 13 цифр, начинающиеся с 978 или 979
    /// - Допускаются дефисы и пробелы (будут удалены при валидации)
    /// 
    /// ## Пример успешного ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": {
    ///     "id": "auto-generated-guid",
    ///     "title": "Война и мир",
    ///     "author": "Лев Толстой",
    ///     "genre": "Классическая литература",
    ///     "publishingHouse": "Эксмо",
    ///     "year": 1869,
    ///     "isbn": "978-5-04-123456-7"
    ///   },
    ///   "message": "Book created successfully"
    /// }
    /// ```
    /// 
    /// ## Пример ответа с ошибками валидации:
    /// ```
    /// {
    ///   "success": false,
    ///   "data": null,
    ///   "message": "Validation failed",
    ///   "errors": [
    ///     "Title is required",
    ///     "Year must be between 1000 and 2026"
    ///   ]
    /// }
    /// ```
    /// </remarks>
    /// <response code="201">Книга успешно создана</response>
    /// <response code="400">Ошибки валидации:
    /// - Пустые обязательные поля
    /// - Превышение лимитов длины
    /// - Некорректный год (вне диапазона 1000 - текущий_год+1)
    /// - Некорректный формат ISBN
    /// </response>
    /// <response code="409">Конфликт - книга с таким ID уже существует (крайне редко)</response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Book>>> CreateBook([FromBody] CreateBookRequest createRequest)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .SelectMany(x => x.Value?.Errors?.Select(e => e.ErrorMessage) ?? [])
                .ToList();

            return BadRequest(new ApiResponse<Book>(
                false, 
                null, 
                "Validation failed", 
                errors));
        }

        var book = MapToEntity(createRequest);
        var result = await _bookService.CreateBookAsync(book);
        
        if (result.IsFailure)
        {
            return BadRequest(new ApiResponse<Book>(
                false, 
                null, 
                "Failed to create book", 
                [result.Error.Message]));
        }

        var createdBook = result.Value;
        return CreatedAtAction(
            nameof(GetBook),
            new { id = createdBook.Id },
            new ApiResponse<Book>(
                true, 
                createdBook, 
                "Book created successfully"));
    }

    /// <summary>
    /// Обновляет все данные существующей книги
    /// </summary>
    /// <param name="id">Уникальный идентификатор обновляемой книги</param>
    /// <param name="updateRequest">Новые данные книги (все поля обязательны)</param>
    /// <returns>Обновленная книга</returns>
    /// <remarks>
    /// ## Пример запроса:
    /// ```
    /// PUT /api/books/123e4567-e89b-12d3-a456-426614174000
    /// Content-Type: application/json
    /// 
    /// {
    ///   "title": "Война и мир (новое издание)",
    ///   "author": "Лев Николаевич Толстой",
    ///   "genre": "Классическая литература",
    ///   "publishingHouse": "АСТ",
    ///   "year": 2024,
    ///   "isbn": "978-5-04-987654-3"
    /// }
    /// ```
    /// 
    /// ## Важно:
    /// - Это полное обновление записи (PUT), все поля должны быть переданы
    /// - ID в URL и теле запроса должны совпадать
    /// - Применяются те же правила валидации, что и при создании
    /// 
    /// ## Пример успешного ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": {
    ///     "id": "123e4567-e89b-12d3-a456-426614174000",
    ///     "title": "Война и мир (новое издание)",
    ///     "author": "Лев Николаевич Толстой",
    ///     "genre": "Классическая литература",
    ///     "publishingHouse": "АСТ",
    ///     "year": 2024,
    ///     "isbn": "978-5-04-987654-3"
    ///   },
    ///   "message": "Book updated successfully"
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Книга успешно обновлена</response>
    /// <response code="400">Ошибки валидации (те же, что и при создании) или некорректный GUID</response>
    /// <response code="404">Книга с указанным ID не найдена</response>
    /// <response code="409">Конфликт данных (крайне редко)</response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<Book>>> UpdateBook(Guid id, [FromBody] UpdateBookRequest updateRequest)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .SelectMany(x => x.Value?.Errors?.Select(e => e.ErrorMessage) ?? [])
                .ToList();

            return BadRequest(new ApiResponse<Book>(
                false, 
                null, 
                "Validation failed", 
                errors));
        }

        var book = MapToEntity(updateRequest);
        var result = await _bookService.UpdateBookAsync(id, book);
        
        if (result.IsFailure)
        {
            var response = new ApiResponse<Book>(
                false, 
                null, 
                "Failed to update book", 
                [result.Error.Message]);

            return result.Error.Type == ErrorType.NotFound 
                ? NotFound(response)
                : BadRequest(response);
        }

        return Ok(new ApiResponse<Book>(
            true, 
            result.Value, 
            "Book updated successfully"));
    }

    /// <summary>
    /// Безвозвратно удаляет книгу из системы
    /// </summary>
    /// <param name="id">Уникальный идентификатор удаляемой книги</param>
    /// <returns>Результат операции удаления</returns>
    /// <remarks>
    /// ## Пример запроса:
    /// ```
    /// DELETE /api/books/123e4567-e89b-12d3-a456-426614174000
    /// ```
    /// 
    /// ## ⚠️ Внимание:
    /// Операция необратима! Удаленную книгу нельзя восстановить.
    /// 
    /// ## Пример успешного ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": true,
    ///   "message": "Book deleted successfully"
    /// }
    /// ```
    /// 
    /// ## Пример ответа при ошибке 404:
    /// ```
    /// {
    ///   "success": false,
    ///   "data": false,
    ///   "message": "Failed to delete book",
    ///   "errors": ["Record not found for id '123e4567-e89b-12d3-a456-426614174000'"]
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Книга успешно удалена</response>
    /// <response code="400">Некорректный формат ID (должен быть валидный GUID)</response>
    /// <response code="404">Книга с указанным ID не найдена</response>
    /// <response code="409">Конфликт - книга не может быть удалена (используется в других процессах)</response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteBook(Guid id)
    {
        var result = await _bookService.DeleteBookAsync(id);
        
        if (result.IsFailure)
        {
            var response = new ApiResponse<bool>(
                false, 
                false, 
                "Failed to delete book", 
                [result.Error.Message]);

            return result.Error.Type == ErrorType.NotFound 
                ? NotFound(response)
                : BadRequest(response);
        }

        return Ok(new ApiResponse<bool>(
            true, 
            true, 
            "Book deleted successfully"));
    }

    /// <summary>
    /// Экспортирует книги в CSV файл
    /// </summary>
    /// <param name="parameters">Параметры фильтрации и сортировки (пагинация игнорируется)</param>
    /// <returns>CSV файл для скачивания</returns>
    /// <remarks>
    /// ## Примеры запросов:
    /// 
    /// **Экспорт всех книг:**
    /// ```
    /// GET /api/books/export/csv
    /// ```
    /// 
    /// **Экспорт с фильтрацией:**
    /// ```
    /// GET /api/books/export/csv?filters.genre=Роман&amp;filters.author=Толстой
    /// ```
    /// 
    /// **Экспорт с сортировкой:**
    /// ```
    /// GET /api/books/export/csv?sorting.sortBy=Author&amp;sorting.direction=Ascending
    /// ```
    /// 
    /// ## Особенности экспорта:
    /// - **Максимум записей**: 50,000 (ограничение для производительности)
    /// - **Формат файла**: UTF-8 CSV с заголовками
    /// - **Имя файла**: books_YYYY-MM-DD_HH-mm-ss.csv
    /// - **Пагинация игнорируется** - экспортируются все найденные записи
    /// - **Content-Type**: text/csv
    /// - **Content-Disposition**: attachment (автоматическое скачивание)
    /// 
    /// ## Структура CSV:
    /// ```
    /// Id,Title,Author,Genre,PublishingHouse,Year,ISBN
    /// "123e4567-e89b-12d3-a456-426614174000","Война и мир","Лев Толстой","Роман","Эксмо",1869,"978-5-04-123456-7"
    /// ```
    /// 
    /// ## Обработка ошибок:
    /// При ошибке возвращается JSON в формате ApiResponse вместо файла.
    /// </remarks>
    /// <response code="200">CSV файл успешно сгенерирован и возвращен для скачивания</response>
    /// <response code="400">Ошибки в параметрах фильтрации или сортировки</response>
    /// <response code="500">Ошибка сервера при генерации файла</response>
    [HttpGet("export/csv")]
    public async Task<ActionResult> ExportToCsv([FromQuery] BookQueryParameters parameters)
    {
        var result = await _bookService.ExportToCsvAsync(parameters);
        
        if (result.IsFailure)
        {
            return BadRequest(new ApiResponse<object>(
                false, 
                null, 
                "Failed to export books", 
                [result.Error.Message]));
        }

        var csvBytes = result.Value;
        var fileName = $"books_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv";
        
        // Для файлов не возвращаем ApiResponse, а сам файл
        return File(csvBytes, "text/csv", fileName);
    }

    /// <summary>
    /// Получает общее количество книг с учетом фильтров (без пагинации)
    /// </summary>
    /// <param name="filters">Фильтры для подсчета (те же, что в GetBooks)</param>
    /// <returns>Количество найденных книг</returns>
    /// <remarks>
    /// ## Примеры запросов:
    /// 
    /// **Общее количество всех книг:**
    /// ```
    /// GET /api/books/count
    /// ```
    /// 
    /// **Количество книг автора:**
    /// ```
    /// GET /api/books/count?author=Толстой
    /// ```
    /// 
    /// **Количество книг в жанре:**
    /// ```
    /// GET /api/books/count?genre=Роман
    /// ```
    /// 
    /// **Количество с комплексной фильтрацией:**
    /// ```
    /// GET /api/books/count?searchTerm=война&amp;yearFrom=1800&amp;yearTo=1900
    /// ```
    /// 
    /// ## Пример успешного ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": 1547,
    ///   "message": "Books count retrieved successfully"
    /// }
    /// ```
    /// 
    /// ## Применение:
    /// - Отображение общего количества в UI
    /// - Расчет количества страниц для пагинации
    /// - Статистика и аналитика
    /// - Показ результатов поиска ("Найдено 42 книги")
    /// </remarks>
    /// <response code="200">Количество успешно подсчитано</response>
    /// <response code="400">Ошибки в параметрах фильтрации (те же, что в GetBooks)</response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpGet("count")]
    public async Task<ActionResult<ApiResponse<long>>> GetBooksCount([FromQuery] BookFilters filters)
    {
        var result = await _bookService.GetBooksCountAsync(filters);
        
        if (result.IsFailure)
        {
            return BadRequest(new ApiResponse<long>(
                false, 
                0, 
                "Failed to get books count", 
                [result.Error.Message]));
        }

        return Ok(new ApiResponse<long>(
            true, 
            result.Value, 
            "Books count retrieved successfully"));
    }

    /// <summary>
    /// Получает список всех уникальных жанров для использования в фильтрах UI
    /// </summary>
    /// <returns>Отсортированный по алфавиту список уникальных жанров</returns>
    /// <remarks>
    /// ## Пример запроса:
    /// ```
    /// GET /api/books/genres
    /// ```
    /// 
    /// ## Пример ответа:
    /// ```
    /// {
    ///   "success": true,
    ///   "data": [
    ///     "Детективы",
    ///     "Классическая литература", 
    ///     "Научная фантастика",
    ///     "Приключения",
    ///     "Романы",
    ///     "Фэнтези"
    ///   ],
    ///   "message": "Genres retrieved successfully"
    /// }
    /// ```
    /// 
    /// ## Применение в UI:
    /// - **Dropdown/Select** для фильтра по жанрам
    /// - **Автокомплит** при вводе жанра
    /// - **Чекбоксы** для множественного выбора жанров
    /// - **Валидация** жанров на фронтенде
    /// - **Статистика** по жанрам
    /// 
    /// ## Особенности:
    /// - Возвращает только уникальные значения
    /// - Исключает пустые и null значения
    /// - Сортирует по алфавиту (А-Я)
    /// - Берет данные из первых 100 записей (оптимизация)
    /// </remarks>
    /// <response code="200">Список жанров успешно получен</response>
    /// <response code="500">Ошибка сервера или базы данных</response>
    [HttpGet("genres")]
    public async Task<ActionResult<ApiResponse<List<string>>>> GetGenres()
    {
        var parameters = new BookQueryParameters 
        { 
            Pagination = new PaginationParameters { Page = 1, PageSize = 100 }
        };
        
        var result = await _bookService.GetBooksAsync(parameters);
        
        if (result.IsFailure)
        {
            return BadRequest(new ApiResponse<List<string>>(
                false, 
                null, 
                "Failed to retrieve genres", 
                [result.Error.Message]));
        }

        var genres = result.Value.Books
            .Select(b => b.Genre)
            .Where(g => !string.IsNullOrEmpty(g))
            .Distinct()
            .OrderBy(g => g)
            .ToList();

        return Ok(new ApiResponse<List<string>>(
            true, 
            genres, 
            "Genres retrieved successfully"));
    }

    #region Private Methods

    /// <summary>
    /// Преобразует DTO создания в доменную сущность Book
    /// </summary>
    private static Book MapToEntity(CreateBookRequest request)
    {
        return new Book
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Author = request.Author,
            Genre = request.Genre,
            PublishingHouse = request.PublishingHouse,
            Year = request.Year,
            ISBN = request.ISBN
        };
    }

    /// <summary>
    /// Преобразует DTO обновления в доменную сущность Book
    /// </summary>
    private static Book MapToEntity(UpdateBookRequest request)
    {
        return new Book
        {
            Title = request.Title,
            Author = request.Author,
            Genre = request.Genre,
            PublishingHouse = request.PublishingHouse,
            Year = request.Year,
            ISBN = request.ISBN
        };
    }

    #endregion
}
