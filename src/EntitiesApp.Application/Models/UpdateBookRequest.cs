using System.ComponentModel.DataAnnotations;

namespace EntitiesApp.Application.Models;

/// <summary>
/// Модель для обновления существующей книги
/// </summary>
public record UpdateBookRequest
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(500, ErrorMessage = "Title cannot exceed 500 characters")]
    public string Title { get; init; } = string.Empty;

    [Required(ErrorMessage = "Author is required")]
    [StringLength(200, ErrorMessage = "Author cannot exceed 200 characters")]
    public string Author { get; init; } = string.Empty;

    [Required(ErrorMessage = "Genre is required")]
    public string Genre { get; init; } = string.Empty;

    [Required(ErrorMessage = "Publishing house is required")]
    public string PublishingHouse { get; init; } = string.Empty;

    [Range(1000, 9999, ErrorMessage = "Year must be between 1000 and 9999")]
    public int Year { get; init; }

    [Required(ErrorMessage = "ISBN is required")]
    public string ISBN { get; init; } = string.Empty;
}