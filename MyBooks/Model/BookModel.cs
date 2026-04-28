using MongoDB.Bson.Serialization.Attributes;
using MyBooks.Common;

namespace MyBooks.Model
{
    public class BookModel
    {
        public required string ISBN { get; set; }

        public required string Title { get; set; }

        public required List<string> Authors { get; set; }

        public string Category { get; set; } = null!;

        public VisibilityStatus Visibility { get; set; }

        public string? Price { get; set; }
    }
}
