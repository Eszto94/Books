using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBooks.BookManagementService.Domain;
using MyBooks.BookService.Domain;
using MyBooks.BookService.Repositories;
using MyBooks.Model;
using MyBooks.UserService.Repositories;

namespace MyBooks.Controllers
{
    [Route("books")]
    [ApiController]
    public class BookController(IBookRepository bookRepository, IUserFriendRepository userFriendRepository) : ControllerBase
    {
        private readonly IBookRepository bookRepository = bookRepository;

        private readonly IUserFriendRepository userFriendRepository = userFriendRepository;

        [HttpGet(Name = "GetBooks")]
        public async Task<IActionResult> GetBooks()
        {
            return Ok(await bookRepository.GetAllBooksAsync());
        }

        [HttpGet(Name = "GetMyBooks")]
        public async Task<IActionResult> GetMyBooks(string userId)
        {
            return Ok(await bookRepository.GetMyBooksAsync(userId));
        }

        [HttpGet(Name = "GetMyFriendsBooks")]
        public async Task<IActionResult> GetMyFriendsBooks(string userId)
        {
            var friends = await userFriendRepository.GetMyUserFriendsAsync(userId);
            var userIds = friends.Select(x => x.UserId).ToList();

            return Ok(await bookRepository.GetMyFriendsBooksAsync(userIds));
        }

        [HttpGet(Name = "GetPublicBooks")]
        public async Task<IActionResult> GetPublicBooks()
        {
            return Ok(await bookRepository.GetPublicBooksAsync());
        }

        [HttpGet(Name = "GetForSaleBooks")]
        public async Task<IActionResult> GetForSaleBooks()
        {
            return Ok(await bookRepository.GetForSaleBooksAsync());
        }

        [HttpPost(Name = "AddBook")]
        public async Task<IActionResult> AddBook(BookModel bookModel, string userId)
        {
            return Ok(await bookRepository.AddBookAsync(bookModel, userId));
        }

        [HttpPut(Name = "UpdateBook")]
        public async Task<IActionResult> UpdateBook(Book book)
        {
            return Ok(await bookRepository.UpdateBookAsync(book));
        }

        [HttpPut(Name = "UpdateBookVisibility")]
        public async Task<IActionResult> UpdateBookVisibility(BookVisibility bookVisibility)
        {
            return Ok(await bookRepository.UpdateBookVisibilityAsync(bookVisibility));
        }

        [HttpDelete(Name = "DeleteBook")]
        public async Task<IActionResult> DeleteBook(string isbn, string userId)
        {
            return Ok(await bookRepository.DeleteBookAsync(isbn, userId));
        }
    }
}
