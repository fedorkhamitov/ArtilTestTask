namespace EntitiesApp.Domain.Common;

public enum ErrorType
{
    None,
    
    // Бизнес-логические ошибки
    Validation,
    NotFound,
    Conflict,
    
    // Инфраструктурные ошибки
    Infrastructure,
    Database,
    Network,
    Timeout,
    ConnectionLost,
    
    // Системные ошибки
    Configuration,
    Security,
    
    // Общие ошибки
    Failure,
    Critical
}