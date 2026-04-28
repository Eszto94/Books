using MongoDB.Driver;
using MyBooks.BookManagementService.Domain;
using MyBooks.BookService.Domain;
using MyBooks.Common;
using MyBooks.Model;
using MyBooks.UserService.Domain;

namespace MyBooks.BookService.Repositories;

public class BookRepository(IMongoDbConnectionFactory dbFactory) : IBookRepository
{
    protected IMongoCollection<Book> Collection => dbFactory.GetDatabase().GetCollection<Book>("Books");
    protected IMongoCollection<BookVisibility> VisibilityCollection => dbFactory.GetDatabase().GetCollection<BookVisibility>("Visibilities");

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        return await Collection.Find(_ => true).ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetMyBooksAsync(string userId)
    {
        var visibilities = await VisibilityCollection.Find(x => x.UserId == userId).ToListAsync();
        var isbns = visibilities.Select(x => x.BookISBN).ToList();

        return await Collection.Find(x => isbns.Contains(x.ISBN)).ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetMyFriendsBooksAsync(List<string> userIds)
    {
        var visibilities = await VisibilityCollection.Find(x => userIds.Contains(x.UserId) && x.Visibility != VisibilityStatus.Private).ToListAsync();
        var isbns = visibilities.Select(x => x.BookISBN).ToList();

        return await Collection.Find(x => isbns.Contains(x.ISBN)).ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetPublicBooksAsync()
    {
        var visibilities = await VisibilityCollection.Find(x => x.Visibility == VisibilityStatus.Public).ToListAsync();
        var isbns = visibilities.Select(x => x.BookISBN).ToList();

        return await Collection.Find(x => isbns.Contains(x.ISBN)).ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetForSaleBooksAsync()
    {
        var visibilities = await VisibilityCollection.Find(x => x.Visibility == VisibilityStatus.ForSale).ToListAsync();
        var isbns = visibilities.Select(x => x.BookISBN).ToList();

        return await Collection.Find(x => isbns.Contains(x.ISBN)).ToListAsync();
    }

    public async Task<bool> AddBookAsync(BookModel bookModel, string userId)
    {
        var result = false;
        
        if (!await Collection.Find(x => x.ISBN == bookModel.ISBN).AnyAsync())
        {
            var book = new Book
            {
                Authors = bookModel.Authors,
                Category = bookModel.Category,
                ISBN = bookModel.ISBN,
                Title = bookModel.Title,
            };
            
            await Collection.InsertOneAsync(book);
        }

        if (!await VisibilityCollection.Find(x => x.BookISBN == bookModel.ISBN && x.UserId == userId).AnyAsync())
        {
            var visibility = new BookVisibility
            {
                BookISBN = bookModel.ISBN,
                Visibility = bookModel.Visibility,
                Price = bookModel.Price,
                UserId = userId
            };

            await VisibilityCollection.InsertOneAsync(visibility);

            result = true;
        }

        return result;
    }

    public async Task<bool> UpdateBookAsync(Book book)
    {
        var result = false;
        
        if (await Collection.Find(x => x.ISBN == book.ISBN).AnyAsync())
        {
            await Collection.ReplaceOneAsync(x => x.ISBN == book.ISBN, book);
            result = true;
        }

        return result;
    }

    public async Task<bool> DeleteBookAsync(string isbn, string userId)
    {
        var result = false;
        
        if (await VisibilityCollection.Find(x => x.BookISBN == isbn && x.UserId == userId).AnyAsync())
        {
            await VisibilityCollection.DeleteOneAsync(x => x.BookISBN == isbn && x.UserId == userId);
            result = true;
        }
        
        if (!await VisibilityCollection.Find(x => x.BookISBN == isbn && x.UserId != userId).AnyAsync())
        {
            await Collection.DeleteOneAsync(x => x.ISBN == isbn);
            result = true;
        }

        return result;
    }

    public async Task<bool> UpdateBookVisibilityAsync(BookVisibility bookVisibility)
    {
        var result = false;

        if (await VisibilityCollection.Find(x => x.Id == bookVisibility.Id).AnyAsync())
        {
            await VisibilityCollection.ReplaceOneAsync(x => x.Id == bookVisibility.Id, bookVisibility);
            result = true;
        }

        return result;
    }
}
