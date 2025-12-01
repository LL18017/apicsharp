
using Microsoft.AspNetCore.Mvc;
using primeraApi.Models.dtos.request;
using primeraApi.Models.dtos.response;
using primeraApi.services;
using primeraApi.services.impl;

namespace primeraApi.Controllers
{


    [ApiController]
    [Route("api/auth")]


    public class AuthController:ControllerBase
    {
        private readonly AuthService _service;

        public AuthController(AuthService service)
        {
            _service = service;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registrar(RegistroRequest request)
        {
            var result = await _service.Registro(request);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var token = await _service.Login(request);
            return Ok(new AuthResponse { Token = token });
        }
    }

}
