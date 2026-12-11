using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EstudeiPassei.Api.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace EstudeiPassei.Api.Services;

public class TokenService
{
    private readonly IConfiguration _configuracao;

    public TokenService(IConfiguration configuracao)
    {
        _configuracao = configuracao;
    }

    public string GerarToken(Usuario usuario)
    {
        var jwt = _configuracao.GetSection("JwtSettings");
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Secret"]!));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
            new Claim("nome", usuario.Nome),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiracaoMinutos = int.TryParse(jwt["ExpirationMinutes"], out var mins) && mins > 0 ? mins : 15;

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiracaoMinutos),
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GerarRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    public string GerarHashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
