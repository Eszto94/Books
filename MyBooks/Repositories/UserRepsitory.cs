using MongoDB.Driver;
using MyBooks.UserService.Domain;
using MyBooks.Common;
using System.Net.WebSockets;

namespace MyBooks.UserService.Repositories
{
    public class UserRepository(IMongoDbConnectionFactory dbFactory) : IUserRepository
    {
        protected IMongoCollection<User> Collection => dbFactory.GetDatabase().GetCollection<User>("Users");

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await Collection.Find(_ => true).ToListAsync();
        }

        public async Task<bool> AddUserAsync(User user)
        {
            var result = false;
            
            if (!await Collection.Find(x => x.Id == user.Id).AnyAsync())
            {
                if (!await Collection.Find(x => x.Name == user.Name).AnyAsync())
                {
                    await Collection.InsertOneAsync(user);
                    result = true;
                }
            }

            return result;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var result = false;
            
            if (await Collection.Find(x => x.Id == user.Id).AnyAsync())
            {
                if (!await Collection.Find(x => x.Name == user.Name).AnyAsync())
                {
                    await Collection.ReplaceOneAsync(x => x.Id == user.Id, user);
                    result = true;
                }
            }

            return result;
        }

        public async Task<bool> DeleteUserAsync(User user)
        {
            var result = false;
            
            if (await Collection.Find(x => x.Id == user.Id).AnyAsync())
            {
                await Collection.DeleteOneAsync(x => x.Id == user.Id);
                result = true;
            }

            return result;
        }

        public async Task<User?> GetUserAsync(string userName, string password)
        {
            return await Collection.Find(x => x.Name == userName && x.Password == password).FirstOrDefaultAsync();
        }
    }
}
