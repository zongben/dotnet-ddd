namespace WebApi.Area.User.Application.Ports;

public interface ICryptService
{
    Task<string> Hash(string plain);
    Task<bool> Verify(string plain, string hash);
}
