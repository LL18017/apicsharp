using Microsoft.AspNetCore.Identity;
using primeraApi.Models.dtos.request;
using primeraApi.Models.entity;

namespace primeraApi.services.inter
{
    public interface IJwtService
    {
        string GetJwtToken(Usuario usuario);

    }
}
