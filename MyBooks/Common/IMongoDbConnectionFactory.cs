using MongoDB.Driver;

namespace MyBooks.Common
{
    public interface IMongoDbConnectionFactory
    {
        string ConnectionString { get; }
        string DatabaseName { get; }
        IMongoDatabase GetDatabase();
    }
}
