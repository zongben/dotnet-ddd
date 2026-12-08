using UserAggregate = WebApi.Area.User.Domain.User;
using UserId = WebApi.Area.User.Domain.UserId;

namespace WebApi.Area.User.Application.Ports;

public interface IUserRepository
{
    Task<UserAggregate?> GetUser(UserId userId);
    Task<UserAggregate?> GetUserByAccount(string account);
    Task<UserAggregate> Create(UserAggregate user);
    Task<UserAggregate> Save(UserAggregate user);
}
