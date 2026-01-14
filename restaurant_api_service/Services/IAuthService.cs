using RestauranteAPI.DTO;

namespace PetPalApp.Business.Services
{
    public interface IAuthService
    {
        string GenerateToken(User user);
        User Authenticate(UserLoginDTO login);
    }
}