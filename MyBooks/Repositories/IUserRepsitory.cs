using MyBooks.UserService.Domain;

namespace MyBooks.UserService.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<bool> AddUserAsync(User user);

        Task<bool> UpdateUserAsync(User user);

        Task<bool> DeleteUserAsync(User user);

        Task<User?> GetUserAsync(string userName, string password);
    }
}

