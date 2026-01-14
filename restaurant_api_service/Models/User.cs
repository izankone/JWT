// En PetPalApp.Domain.Entities
public class User
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; } // En producción se usa PasswordHash
    public string Role { get; set; }     // "Admin" o "User"
}