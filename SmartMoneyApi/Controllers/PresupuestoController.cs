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

    public class PresupuestoController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PresupuestoController(AppDbContext db) { _db = db; }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrent()
        {
            var userId = GetUserId();
            var now = DateTime.UtcNow;
            var b = await _db.Budgets.FirstOrDefaultAsync(x => x.UserId == userId && x.Mes == now.Month && x.Año == now.Year);
            return Ok(b);
        }

        [HttpPost]
        public async Task<IActionResult> SetBudget([FromBody] Presupuesto dto)
        {
            var userId = GetUserId();
            dto.UserId = userId;
            var existing = await _db.Budgets.FirstOrDefaultAsync(x => x.UserId == userId && x.Mes == dto.Mes && x.Año == dto.Año);
            if (existing != null)
            {
                existing.Monto = dto.Monto;
            }
            else
            {
                _db.Budgets.Add(dto);
            }
            await _db.SaveChangesAsync();
            return Ok(dto);
        }

    }
}
