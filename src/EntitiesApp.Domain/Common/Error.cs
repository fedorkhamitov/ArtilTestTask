namespace EntitiesApp.Domain.Common;

public record Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }

    private Error(string code, string message, ErrorType type)
    {
        Code = code;
        Message = message;
        Type = type;
    }

    // Бизнес-ошибки
    public static Error Validation(string code, string message) 
        => new(code, message, ErrorType.Validation);
    
    public static Error NotFound(string code, string message) 
        => new(code, message, ErrorType.NotFound);
    
    public static Error Conflict(string code, string message) 
        => new(code, message, ErrorType.Conflict);

    // Инфраструктурные ошибки
    public static Error Database(string code, string message) 
        => new(code, message, ErrorType.Database);
    
    public static Error ConnectionLost(string code, string message) 
        => new(code, message, ErrorType.ConnectionLost);
    
    public static Error Infrastructure(string code, string message) 
        => new(code, message, ErrorType.Infrastructure);

    // Общие ошибки
    public static Error Failure(string code, string message) 
        => new(code, message, ErrorType.Failure);
}