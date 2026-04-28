using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace MyBooks.BookService.Domain;

public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]

    public string ISBN { get; set; } = null!;

    [BsonElement("Name")] //így tárolja MongoDB-ben
    public string Title { get; set; } = null!;

    public List<string> Authors { get; set; } = new List<string>();

    public string Category { get; set; } = null!;
}
