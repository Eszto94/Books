using MyBooks.BookManagementService.Domain;
using MyBooks.BookService.Domain;
using MyBooks.Model;

namespace MyBooks.BookService.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooksAsync();

    Task<IEnumerable<Book>> GetMyBooksAsync(string userId);

    Task<IEnumerable<Book>> GetMyFriendsBooksAsync(List<string> userIds);

    Task<IEnumerable<Book>> GetPublicBooksAsync();

    Task<IEnumerable<Book>> GetForSaleBooksAsync();

    Task<bool> AddBookAsync(BookModel bookModel, string userId);

    Task<bool> UpdateBookAsync(Book book);

    Task<bool> DeleteBookAsync(string isbn, string userId);

    Task<bool> UpdateBookVisibilityAsync(BookVisibility bookVisibility);
}
