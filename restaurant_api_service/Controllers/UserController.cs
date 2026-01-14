using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize] // Requiere token para todo el controlador
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin")] // Solo el Admin puede ver todos los usuarios
    public IActionResult GetAll() 
    { 
        /* ... */ 
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        // Ejemplo de CheckAccessToResource (punto 10 de tu guía)
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        if (currentUserId != id.ToString() && !User.IsInRole("Admin"))
            return Forbid("No puedes borrar a otro usuario si no eres Admin");

        return Ok("Borrado");
    }
}