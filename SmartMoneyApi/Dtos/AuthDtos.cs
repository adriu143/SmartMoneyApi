namespace SmartMoneyApi.Dtos
{
        public record RegisterDto(string Email, string Password, string Nombre);
        public record LoginDto(string Email, string Password);
    

}

