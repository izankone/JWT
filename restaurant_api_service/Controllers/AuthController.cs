using Microsoft.AspNetCore.Mvc;
using PetPalApp.Business.Services;
using PetPalApp.Domain.DTO;

namespace PetPalApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        // Inyección de dependencias del servicio de autenticación
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Endpoint público: NO lleva [Authorize] para permitir el acceso inicial
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDTO login)
        {
            // 1. Paso de autenticación: Validar si el usuario existe (CheckCredentials)
            var user = _authService.Authenticate(login);

            if (user != null)
            {
                // 2. Si es válido, generamos el token con sus Claims (GenerateToken)
                var token = _authService.GenerateToken(user);
                
                // 3. Devolvemos el token al cliente con un estado 200 OK (GetToken)
                return Ok(new { token = token });
            }

            // Si falla, devolvemos 401 Unauthorized
            return Unauthorized("Usuario o contraseña incorrectos");
        }
    }
}