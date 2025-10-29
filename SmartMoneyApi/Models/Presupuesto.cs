namespace SmartMoneyApi.Models
{
    public class Presupuesto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int Mes { get; set; } // 1-12
        public int Año { get; set; }
        public decimal Monto { get; set; }

    }
}
