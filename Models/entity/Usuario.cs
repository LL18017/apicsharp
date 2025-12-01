using primeraApi.Models.dtos.request;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace primeraApi.Models.entity
{
    [Table("Usuario")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int Id { get; set; }
        [Column("nombre")]
        public string Nombre { get; set; }
        [Column("correo")]
        public string Correo { get; set; }
        [Column("password_hash")]
        public string PasswordHash { get; set; }
        [Column("activo")]
        public Boolean Activo {  get; set; }
        [Column("creado_en")]
        public DateTime Creado {  get; set; }

        public Usuario()
        {

        }
        public Usuario(RegistroRequest user)
        {
            this.Correo=user.Correo;
            this.PasswordHash=user.Password;
            this.Nombre=user.Nombre;
        }
    }
}
