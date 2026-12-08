using System.Threading;
using System.Threading.Tasks;
using UserAggregate = WebApi.Area.User.Domain.User;
using UserId = WebApi.Area.User.Domain.UserId;

namespace WebApi.Area.User.Application.Ports;

public interface IUserRepository
{
    Task<UserAggregate?> GetUser(UserId userId, CancellationToken cancellationToken = default);
    Task<UserAggregate?> GetUserByAccount(
        string account,
        CancellationToken cancellationToken = default
    );
    Task<UserAggregate> Create(
        UserAggregate user,
        CancellationToken cancellationToken = default
    );
    Task<UserAggregate> Save(UserAggregate user, CancellationToken cancellationToken = default);
}
