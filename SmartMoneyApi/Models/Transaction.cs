namespace SmartMoneyApi.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public decimal Monto { get; set; }
        public string? Categoria { get; set; }
        public string? Nota { get; set; }
        public DateTime Fecha { get; set; }
        public bool EsGasto { get; set; }

    }
}
