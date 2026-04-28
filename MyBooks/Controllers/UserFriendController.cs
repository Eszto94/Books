using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBooks.UserService.Domain;
using MyBooks.UserService.Repositories;

namespace MyBooks.Controllers
{
    [Route("userfriends")]
    [ApiController]
    public class UserFriendController(IUserFriendRepository userFriendRepository) : ControllerBase
    {
        private readonly IUserFriendRepository userFriendRepository = userFriendRepository;

        [HttpGet(Name = "GetUserFriends")]
        public async Task<IActionResult> GetUserFriends()
        {
            return Ok(await userFriendRepository.GetUserFriendsAsync());
        }

        [HttpGet(Name = "GetMyUserFriends")]
        public async Task<IActionResult> GetMyUserFriends(string userId)
        {
            return Ok(await userFriendRepository.GetMyUserFriendsAsync(userId));
        }

        [HttpPost(Name = "AddUserFriend")]
        public async Task<IActionResult> AddUserFriend(UserFriend userFriend)
        {
            return Ok(await userFriendRepository.AddUserFriendAsync(userFriend));
        }

        [HttpDelete(Name = "DeleteUserFriend")]
        public async Task<IActionResult> DeleteUserFriend(UserFriend userFriend)
        {
            return Ok(await userFriendRepository.DeleteUserFriendAsync(userFriend));
        }

    }
}
