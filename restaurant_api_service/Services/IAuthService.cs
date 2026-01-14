using PetPalApp.Domain.DTO;
using PetPalApp.Domain.Entities; // Ajusta según tu namespace de User

namespace PetPalApp.Business.Services
{
    public interface IAuthService
    {
        string GenerateToken(User user);
        User Authenticate(UserLoginDTO login);
    }
}