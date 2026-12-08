using System.Threading;
using System.Threading.Tasks;
using OneOf;
using WebApi.Area.User.Application.Exceptions;
using WebApi.Area.User.Application.Ports;
using WebApi.Area.User.Domain;
using WebApi.Shared;
using UserAggregate = WebApi.Area.User.Domain.User;

namespace WebApi.Area.User.Application;

public record RegisterResult
{
    public required string Account { get; init; }
    public required string UserName { get; init; }
}

public record RegisterCommand
{
    public required string Account { get; init; }
    public required string Password { get; init; }
    public required string UserName { get; init; }
}

public class RegisterHandler(IUserRepository userRepository, ICryptService cryptService)
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ICryptService _cryptService = cryptService;

    public async Task<OneOf<OkResult<RegisterResult>, ErrResult<ERROR_CODES>>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken
    )
    {
        var isUserExists =
            await _userRepository.GetUserByAccount(request.Account, cancellationToken) is not null;
        if (isUserExists)
        {
            return Result.Err(ERROR_CODES.ACCOUNT_IS_USED);
        }

        var user = UserAggregate.Create(
            UserId.Create(GID.Create()),
            request.Account,
            await _cryptService.Hash(request.Password, cancellationToken),
            request.UserName
        );

        try
        {
            await _userRepository.Create(user, cancellationToken);
        }
        catch (AccountAlreadyExistsException)
        {
            return Result.Err(ERROR_CODES.ACCOUNT_IS_USED);
        }

        return Result.Ok(new RegisterResult { Account = user.Account, UserName = user.UserName });
    }
}
