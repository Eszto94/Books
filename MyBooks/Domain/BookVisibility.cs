using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MyBooks.Common;

namespace MyBooks.BookManagementService.Domain
{
    public class BookVisibility
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        public string BookISBN {  get; set; } = string.Empty;

        [BsonElement("Visibility")]
        public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Private;

        public string? Price { get; set; } = null;

    }
}
