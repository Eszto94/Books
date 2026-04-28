using MongoDB.Driver;
using MyBooks.UserService.Domain;
using MyBooks.Common;
using System.Net.WebSockets;

namespace MyBooks.UserService.Repositories
{
    public class UserFriendRepository(IMongoDbConnectionFactory dbFactory) : IUserFriendRepository
    {
        protected IMongoCollection<UserFriend> Collection => dbFactory.GetDatabase().GetCollection<UserFriend>("UserFriends");

        public async Task<IEnumerable<UserFriend>> GetUserFriendsAsync()
        {
            return await Collection.Find(_ => true).ToListAsync();
        }

        public async Task<IEnumerable<UserFriend>> GetMyUserFriendsAsync(string userId)
        {
            return await Collection.Find(x => x.UserId == userId).ToListAsync();
        }

        public async Task<bool> AddUserFriendAsync(UserFriend userFriend)
        {
            var result = false;

            if (!await Collection.Find(x => x.UserId == userFriend.UserId && x.FriendId == userFriend.FriendId).AnyAsync())
            {
                await Collection.InsertOneAsync(userFriend);
                result = true;
            }

            return result;
        }

        public async Task<bool> DeleteUserFriendAsync(UserFriend userFriend)
        {
            var result = false;

            if (await Collection.Find(x => x.Id == userFriend.Id).AnyAsync())
            {
                await Collection.DeleteOneAsync(x => x.Id == userFriend.Id);
                result = true;
            }

            return result;
        }
    }
}

