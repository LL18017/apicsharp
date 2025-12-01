using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using primeraApi.Data;
using primeraApi.Models.dtos.request;
using primeraApi.Models.dtos.response;
using primeraApi.Models.entity;
using primeraApi.services.inter;

namespace primeraApi.services.impl
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IJwtService _jwt;

        public AuthService(
            ApplicationDbContext context,
            JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
            _passwordHasher=new PasswordHasher<Usuario>();
        }

        public async Task<string> Login(LoginRequest user)
        {
            ArgumentNullException.ThrowIfNull(user.Correo);
            ArgumentNullException.ThrowIfNull(user.password);

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Correo == user.Correo);

            if (usuario == null)
                throw new Exception("Usuario no existe");

            var result = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                user.password
            );

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Contraseña incorrecta");

            return _jwt.GetJwtToken(usuario);
        }


        public async Task<RegistroResponse> Registro(RegistroRequest registro)
        {
            ArgumentNullException.ThrowIfNull(registro);
            ArgumentNullException.ThrowIfNull(registro.Password);
            ArgumentNullException.ThrowIfNull(registro.Nombre);
            ArgumentNullException.ThrowIfNull(registro.Correo);

            var Usuario = new Usuario
            {
                Nombre = registro.Nombre,
                Correo = registro.Correo,
            };
            Usuario.PasswordHash = _passwordHasher.HashPassword(Usuario, registro.Password);

            _context.Usuario.Add(Usuario);
            await _context.SaveChangesAsync();

            return new RegistroResponse(Usuario);
        }

        
    }
}
