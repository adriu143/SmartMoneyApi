using Microsoft.AspNetCore.Mvc;
using SmartMoneyApi.Data;
using SmartMoneyApi.jwt;
using SmartMoneyApi.Models;
using SmartMoneyApi.Dtos;

namespace SmartMoneyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;
        public AuthController(AppDbContext db, IConfiguration cfg)
        {
            _db = db; _cfg = cfg;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (_db.Users.Any(u => u.Email == dto.Email)) return BadRequest(new { message = "El correo ya está en uso" });
            var user = new User { Email = dto.Email, Nombre = dto.Nombre, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password) };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _db.Users.SingleOrDefault(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return Unauthorized(new { message = "Credenciales inválidas" });
            var token = JwtHelpers.GenerateToken(user, _cfg);
            return Ok(new { token, nombre = user.Nombre });
        }

    }
}
