using primeraApi.Models.entity;

namespace primeraApi.Models.dtos.response
{
    public class RegistroResponse
    {
        public int Id { get; set; }
        public string nombre {  get; set; }
        public string correo { get; set; }

        public RegistroResponse(Usuario user)
        {
            this.Id = user.Id;
            this.nombre =user.Nombre;
            this.correo =user.Correo;

        }
    }
}
