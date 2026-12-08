using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WebApi.Area.User.Application.Ports;
using ApplicationJwtPayload = WebApi.Area.User.Application.Models.JwtPayload;

namespace WebApi.Area.User.Infra;

public class TokenService(IConfiguration config) : ITokenService
{
    private readonly IConfiguration _config = config;

    public string GenerateToken(ApplicationJwtPayload payload)
    {
        var jwt = _config.GetSection("Jwt");

        var claims = new Claim[]
        {
            new("UserId", payload.UserId),
            new("UserName", payload.UserName),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
