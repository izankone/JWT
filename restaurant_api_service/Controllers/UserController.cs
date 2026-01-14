using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestauranteAPI.Services;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController(IRepositoryGeneric<User> userRepository) : ControllerBase
{
    private readonly IRepositoryGeneric<User> _userRepository = userRepository;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAll() 
    { 
        var users = _userRepository.GetAllEntities();
        return Ok(users); // CORRECCIÓN: Ahora devuelve un valor
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        if (currentUserId != id.ToString() && !User.IsInRole("Admin"))
            return Forbid("No tienes permiso");

        return Ok("Borrado");
    }
}