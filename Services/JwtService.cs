using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FoodFlowApi.DTOs;
using FoodFlowApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace FoodFlowApi.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateJwt(UsuarioResponseDTO dto)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, dto.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, dto.Perfil == Perfil.ADMIN ? "Admin" : "Cliente")
        };

        var jwtKey = _config["Jwt:Key"] ?? throw new Exception("JWT Key não configurada");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "unitins-jwt",
            audience: _config["Jwt:Audience"] ?? "foodflow-app",
            claims: claims,
            expires: DateTime.Now.AddHours(24),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}