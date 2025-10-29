using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMoneyApi.Data;
using SmartMoneyApi.Models;
using System.Security.Claims;

namespace SmartMoneyApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]

    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TransactionsController(AppDbContext db) { _db = db; }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = GetUserId();
            var tx = await _db.Transactions.Where(t => t.UserId == userId).OrderByDescending(t => t.Fecha).ToListAsync();
            return Ok(tx);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Transaction dto)
        {
            var userId = GetUserId();
            dto.UserId = userId;
            dto.Fecha = dto.Fecha == default ? DateTime.UtcNow : dto.Fecha;
            _db.Transactions.Add(dto);
            await _db.SaveChangesAsync();
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var tx = await _db.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (tx == null) return NotFound();
            _db.Transactions.Remove(tx);
            await _db.SaveChangesAsync();
            return NoContent();
        }

    }
}
