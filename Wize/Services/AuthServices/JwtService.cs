using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AfricanCultureAPI.Handler;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Wize.DataContext;
using Wize.Model.Auth;

namespace Wize.Services.AuthServices
{
    public class JwtService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;

        public JwtService(AppDbContext appDbContext, IConfiguration configuration)
        {
            _appDbContext = appDbContext;
            _configuration = configuration;
        }

        public async Task<LoginResponseModel?> Authenticate(LoginRequestModel request)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Password))
            {
                Console.WriteLine($"Username of password is empty");
                return null;
            }

            var user = await _appDbContext.Users.FirstOrDefaultAsync(x => x.FullName == request.UserName);

            if (user == null)
            {
                Console.WriteLine($"User not found: {request.UserName}");
                return null;
            }

            if (string.IsNullOrEmpty(user.Password))
            {
                Console.WriteLine("User account has no password set");
                return null;
            }

            if (!PasswordHashHandler.VerifyPassword(request.Password, user.Password)) 
            {
                Console.WriteLine("Password verification failed");
                return null;
            }

            // Verify JWT config values exist
            var issuer = _configuration["JwtConfig:Issuer"];
            var audience = _configuration["JwtConfig:Audience"];
            var key = _configuration["JwtConfig:Key"];

            if (string.IsNullOrEmpty(issuer)) Console.WriteLine("Issuer is missing in config");
            if (string.IsNullOrEmpty(audience)) Console.WriteLine("Audience is missing in config");
            if (string.IsNullOrEmpty(key)) Console.WriteLine("Key is missing in config");

            var tokenValidityMins = _configuration.GetValue<int>("JwtConfig:DurationInMinutes");
            var tokenExpiry = DateTime.UtcNow.AddMinutes(tokenValidityMins);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                      new Claim(JwtRegisteredClaimNames.Name, request.UserName),
            // Add more claims as needed
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),

                Expires = tokenExpiry,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                    SecurityAlgorithms.HmacSha512Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var sercurityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(sercurityToken);

            return new LoginResponseModel
            {
                AccessToken = accessToken,
                UserName = request.UserName,
                ExpiresIn = (int)tokenExpiry.Subtract(DateTime.UtcNow).TotalSeconds
            };

        }
    }
}
