namespace primeraApi.Models.dtos.request
{
    public class LoginRequest
    {
        public required string Correo { get; set; }
        public required string password { get; set; }
    }
}
