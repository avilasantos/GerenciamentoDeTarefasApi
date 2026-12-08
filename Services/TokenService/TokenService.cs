
using GerenciamentoDeTarefasApi.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public static class TokenService
{
  public static string GerarToken(Usuario usuario, IConfiguration configuration)
  {
    var chaveJwt = configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("Chave JWT não configurada.");

    var chave = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(chaveJwt)
    );

    var credenciais = new SigningCredentials(
        chave,
        SecurityAlgorithms.HmacSha256
    );

    var claims = new[]
    {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nome)
        };

    var token = new JwtSecurityToken(
        issuer: "SeuSistema",
        audience: "SeuSistema",
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: credenciais
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
