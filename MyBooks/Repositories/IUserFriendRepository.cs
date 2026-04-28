using MyBooks.UserService.Domain;

namespace MyBooks.UserService.Repositories;

public interface IUserFriendRepository
{
    Task<IEnumerable<UserFriend>> GetUserFriendsAsync();

    Task<IEnumerable<UserFriend>> GetMyUserFriendsAsync(string userId);

    Task<bool> AddUserFriendAsync(UserFriend userFriend);

    Task<bool> DeleteUserFriendAsync(UserFriend userFriend);
}

