using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using usuario.api.Domain.Entities;
using usuario.api.Domain.Interfaces;

namespace usuario.api.Infra.Security
{
    public class TokenService(IConfiguration configuration) : ITokenService
    {
        public string GerarToken(UsuarioEntity usuario)
        {
            var keyStr = configuration["JwtSettings:Secret"] 
                ?? throw new InvalidOperationException("JWT Secret Key não configurada.");
            var issuer = configuration["JwtSettings:Issuer"];
            var audience = configuration["JwtSettings:Audience"];
            var expirationInMinutesStr = configuration["JwtSettings:ExpirationInMinutes"] ?? "120";

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(keyStr);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nome),
                    new Claim(ClaimTypes.Email, usuario.Email)
                ]),
                Expires = DateTime.UtcNow.AddMinutes(double.Parse(expirationInMinutesStr)),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), 
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
