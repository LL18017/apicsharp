using primeraApi.Models.dtos.request;
using primeraApi.Models.dtos.response;
using primeraApi.Models.entity;

namespace primeraApi.services.inter
{
    public interface IAuthService
{
        public Task<string> Login(LoginRequest user);
        public Task<RegistroResponse> Registro(RegistroRequest registro);
}
    
    
}
