namespace primeraApi.Models.dtos.request
{
    public class RegistroRequest
    {
        public required string  Nombre {  get; set; }
        public required string Correo { get; set; }
        public required string Password { get; set; }
    }
}
