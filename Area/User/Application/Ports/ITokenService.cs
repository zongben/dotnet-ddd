using WebApi.Area.User.Application.Models;

namespace WebApi.Area.User.Application.Ports;

public interface ITokenService
{
    string GenerateToken(JwtPayload payload);
}
