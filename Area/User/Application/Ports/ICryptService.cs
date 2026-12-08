using System.Threading;
using System.Threading.Tasks;

namespace WebApi.Area.User.Application.Ports;

public interface ICryptService
{
    Task<string> Hash(string plain, CancellationToken cancellationToken = default);
    Task<bool> Verify(string plain, string hash, CancellationToken cancellationToken = default);
}
