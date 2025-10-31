using APIProject.DTO;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<GetAllUserDTO>>> GetAllUsers()
        {
            return Ok(await _userService.GetAll());
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDTO>> GetUserById(int id)
        {
            var user = await _userService.GetBy(id);
            if (user == null) return NotFound();

            var currentUserName = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (role != "Admin" && user.UserName != currentUserName)
                return Forbid();

            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<UserDTO>> CreateUser(CreateUserDTO dto)
        {
            return Ok(await _userService.Add(dto));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<UserDTO>> UpdateUser(int id, UserDTO dto)
        {
            var currentUserName = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (role != "Admin" && dto.UserName != currentUserName)
                return Forbid();

            return Ok(await _userService.Put(id, dto));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var deleted = await _userService.Delete(id);
            return deleted != null ? Ok() : NotFound();
        }
    }
}
