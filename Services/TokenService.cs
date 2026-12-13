using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MiDespensa.Api.Models;

namespace MiDespensa.Api.Services;

public class TokenService
{
    private readonly IConfiguration _cfg;
    public TokenService(IConfiguration cfg) => _cfg = cfg;

    public string Generar(Usuario u)
    {
        // Usamos la misma llave exacta que pusimos en Program.cs
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ESTA_ES_UNA_CLAVE_SUPER_SECRETA_Y_LARGA_PARA_EL_TOKEN_12345"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, u.Email),
            new Claim("nombre", u.Nombre)
        };

        var token = new JwtSecurityToken(
            issuer: "MiDespensa",
            audience: "MiDespensaUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}