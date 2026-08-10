using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;


public class JwtHelper : ITokenHelper
{
    private readonly IConfiguration _configuration;

    public JwtHelper(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string CreateToken(User user)
    {
        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

        var tokenOptionsSection = _configuration.GetSection("TokenOptions");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptionsSection["SecurityKey"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            // KRİTİK: JWT standardının "exp" claim'i UTC bekler. DateTime.Now
            // kullanmak, sunucu farklı bir timezone'a taşındığında token
            // sürelerinin beklenenden erken/geç dolmasına yol açar.
            Expires = DateTime.UtcNow.AddDays(1),
            SigningCredentials = creds,
            Issuer = tokenOptionsSection["Issuer"],
            Audience = tokenOptionsSection["Audience"]
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}