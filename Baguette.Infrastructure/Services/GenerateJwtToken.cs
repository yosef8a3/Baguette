using Baguette.Application.Interfaces;
using Baguette.Shared.Constants;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson.IO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;



namespace Baguette.Infrastructure.Services;
public class JwtTokenProvider : IGenerateJwtToken
{
    private readonly JwtConfig _jwtConfig;
    private readonly IUserRepository _userRepository;
    private readonly IHostEnvironment _env;

    public JwtTokenProvider(IOptions<JwtConfig> jwtConfig,
        IUserRepository userRepository,
        IHostEnvironment env)
    {
        _jwtConfig = jwtConfig.Value;
        _userRepository = userRepository;
        _env = env;
        using StreamReader file = File.OpenText(_env.ContentRootPath + "/JsonFiles/OnlineServiceBranchGroup.json");
    }

    public async Task<string> GenerateJwtToken(Guid userId, string maintenanceUser = null, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.FindByIdAsync(userId, cancellationToken);

        IDictionary<string, string> dictionary = new Dictionary<string, string>();

        var userDataClaimValue = JsonConvert.SerializeObject(dictionary);

        var tokenHandler = new JwtSecurityTokenHandler();

        var key = Encoding.ASCII.GetBytes(_jwtConfig.Secret);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.Sid, userId),
                new Claim(ClaimTypes.UserData, userDataClaimValue),
                new Claim(ClaimTypes.Name, $"{user.FullName}")
            }),
            Expires = DateTime.UtcNow.AddHours(24),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        if (maintenanceUser is not null)
        {
            tokenDescriptor.Subject.AddClaim(new Claim("maintenance_user", maintenanceUser));
        }
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
