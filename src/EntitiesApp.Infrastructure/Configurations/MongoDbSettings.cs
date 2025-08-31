namespace EntitiesApp.Infrastructure.Configurations;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string BooksCollectionName { get; set; } = "books";
    public string UsersCollectionName { get; set; } = "users";
}