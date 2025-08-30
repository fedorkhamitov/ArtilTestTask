using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EntitiesApp.Domain.Entities;

public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonElement("author")]
    public string Author { get; set; } = default!;

    [BsonElement("title")]
    public string Title { get; set; } = default!;

    [BsonElement("publishingHouse")]
    public string PublishingHouse { get; set; } = default!;

    [BsonElement("year")]
    public int Year { get; set; }

    [BsonElement("isbn")]
    public string ISBN { get; set; } = default!;

    [BsonElement("genre")]
    public string Genre { get; set; } = default!;
}