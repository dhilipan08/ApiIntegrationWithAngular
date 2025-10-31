using APIProject.Data;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIProject.Interface;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly AutomobileContext _context;
        private readonly IToken _tokenService;

        public TokenController(AutomobileContext context, IToken tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] User userData)
        {
            if (userData != null &&
                (!string.IsNullOrEmpty(userData.Email) || !string.IsNullOrEmpty(userData.UserName)))
            {
                var user = await GetUser(userData.Email, userData.UserName);
                if (user != null)
                {
                    var token = _tokenService.GenerateToken(user);
                    return Ok(new
                    {
                        token,
                        user.UserName,
                        user.Email,
                        role = user.UserName?.ToLower() == "admin" ? "Admin" : "User"
                    });
                }
                return BadRequest("Invalid credentials");
            }
            return BadRequest("Invalid request data");
        }

        private async Task<User?> GetUser(string? email, string? username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u =>
                    (u.Email == email || u.UserName == username));
        }
    }
}
