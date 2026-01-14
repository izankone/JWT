using RestauranteAPI.DTO;

namespace RestauranteAPI.Services
{
    public interface IAuthService
    {
        string GenerateToken(User user);
        User Authenticate(UserLoginDTO login);
    }
}