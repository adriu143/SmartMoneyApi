using SmartMoneyApi.Models;
using BCrypt.Net;

namespace SmartMoneyApi.Data
{
    public static class DataSeeder
    {
         public static void Seed(AppDbContext db)
            {
             if (!db.Users.Any())
                {
                    var demo = new User { Email = "demo@smartmoney.com", 
                        Nombre = "Usuario Demo", 
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("demopass") };
                    db.Users.Add(demo);
                    db.SaveChanges();

                    // Agregar transacciones demo
                    var txs = new List<Transaction> {
                    new Transaction { UserId = demo.Id, Monto = -45.50m, Categoria = "Comida", Nota = "Almuerzo", Fecha = DateTime.UtcNow.AddDays(-2), EsGasto = true },
                    new Transaction { UserId = demo.Id, Monto = -120m, Categoria = "Transporte", Nota = "Taxi", Fecha = DateTime.UtcNow.AddDays(-5), EsGasto = true },
                    new Transaction { UserId = demo.Id, Monto = 1200m, Categoria = "Sueldo", Nota = "Pago mensual", Fecha = DateTime.UtcNow.AddDays(-20), EsGasto = false }
                };
                    db.Transactions.AddRange(txs);

                    // Presupuesto demo (mes actual)
                    var now = DateTime.UtcNow;
                    db.Budgets.Add(new Presupuesto { UserId = demo.Id, Mes = now.Month, Año = now.Year, Monto = 800m });

                    db.SaveChanges();
             }
         }
    }
}
