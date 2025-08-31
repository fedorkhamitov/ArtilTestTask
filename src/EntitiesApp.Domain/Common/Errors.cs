namespace EntitiesApp.Domain.Common;

public static class Errors
{
    public static class General
    {
        public static Error ValueIsInvalid(string? name = null)
            => Error.Validation("value.is.invalid", $"{name ?? "value"} is invalid");
        
        public static Error NotFound(Guid? id = null)
            => Error.NotFound("record.not.found", $"Record not found{(id == null ? "" : $" for id '{id}'")}");
        
        public static Error ValueIsRequired(string? name = null)
            => Error.Validation("value.is.required", $"{name ?? "Value"} is required");

        public static Error ValueIsAlreadyExists(string? name = null)
            => Error.Conflict("value.already.exists", $"{name ?? "Value"} already exists");

        public static Error UsedInReceiptDocuments(string? name = null)
            => Error.Conflict("is.used.in.receipt.documents", $"{name ?? "Value"} is used in receipt documents");
    }

    public static class Database
    {
        // Все проблемы с соединением
        public static Error ConnectionProblem(string? details = null)
            => Error.ConnectionLost("db.connection.problem", 
                $"Database connection problem{(details != null ? $": {details}" : "")}");

        // Все остальные проблемы с базой данных
        public static Error OperationFailed(string? details = null)
            => Error.Database("db.operation.failed", 
                $"Database operation failed{(details != null ? $": {details}" : "")}");
    }

    public static class Infrastructure
    {
        public static Error ConfigurationMissing(string configKey)
            => Error.Infrastructure("config.missing", 
                $"Required configuration '{configKey}' is missing");

        public static Error ExternalServiceUnavailable(string serviceName, string? endpoint = null)
            => Error.Infrastructure("external.service.unavailable", 
                $"External service '{serviceName}' is unavailable{(endpoint != null ? $" at {endpoint}" : "")}");
    }
    
    public static class Authentication
    {
        public static Error InvalidCredentials()
            => Error.Validation("auth.invalid.credentials", "Invalid username or password");

        public static Error UserAlreadyExists(string? field = null)
            => Error.Conflict("auth.user.exists", $"User with this {field ?? "credentials"} already exists");

        public static Error TokenInvalid()
            => Error.Validation("auth.token.invalid", "Invalid or expired token");

        public static Error InsufficientPermissions()
            => Error.Validation("auth.insufficient.permissions", "Insufficient permissions to perform this action");

        public static Error UserNotActive()
            => Error.Validation("auth.user.not.active", "User account is not active");
    }
}