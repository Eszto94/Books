using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyBooks.UserService.Domain;
using MyBooks.UserService.Repositories;

namespace MyBooks.Controllers
{
    [Route("users")]
    [ApiController]
    public class UserController(IUserRepository userRepository) : ControllerBase
    {
        private readonly IUserRepository userRepository = userRepository;

        [HttpGet(Name = "GetUsers")]
        public async Task<IActionResult> Get()
        {
            return Ok(await userRepository.GetAllUsersAsync());
        }

        [HttpPost(Name = "AddUser")]
        public async Task<IActionResult> AddUser(User user)
        {
            var result = await userRepository.AddUserAsync(user);
            return Ok(result);
        }

        [HttpPut(Name = "ChangePassword")]
        public async Task<IActionResult> ChangePassword(User user)
        {
            var result = await userRepository.UpdateUserAsync(user);
            return Ok(result);
        }

        [HttpDelete(Name = "DeleteUser")]
        public async Task<IActionResult> DeleteUser(User user)
        {
            var result = await userRepository.DeleteUserAsync(user);
            return Ok(result);
        }
    }
}
