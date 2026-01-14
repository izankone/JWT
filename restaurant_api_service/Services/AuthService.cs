using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RestauranteAPI.DTO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace RestauranteAPI.Services
{
   public class AuthService(IConfiguration config, IRepositoryGeneric<User> userRepository) : IAuthService
{
    private readonly IConfiguration _config = config;
    private readonly IRepositoryGeneric<User> _userRepository = userRepository;
    
        public User Authenticate(UserLoginDTO login)
        {
            // Busca al usuario por email (esto es un ejemplo, ajusta a tu lógica de repositorio)
            var user = _userRepository.GetAllEntities()
                .FirstOrDefault(u => u.Email == login.Email && u.Password == login.Password); 
            
            return user;
        }

     public string GenerateToken(User user)
{
        // 1. Usas la clave de tu appsettings
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
    
        // 2. IMPORTANTE: Cambia 'securityKey' por 'key' aquí
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),            
                new Claim(ClaimTypes.Role, user.Role.ToString()),         
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) 
            };

            var token = new JwtSecurityToken(
                issuer: _config["JWT:Issuer"],
                audience: _config["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public interface IRepositoryGeneric<T>    {
        IEnumerable<T> GetAllEntities();
    }
}