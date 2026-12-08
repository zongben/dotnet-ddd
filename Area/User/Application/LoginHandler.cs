using System.Threading;
using System.Threading.Tasks;
using OneOf;
using WebApi.Area.User.Application.Models;
using WebApi.Area.User.Application.Ports;
using WebApi.Shared;

namespace WebApi.Area.User.Application;

public record LoginResult
{
    public required string Token { get; init; }
}

public record LoginCommand
{
    public required string Account { get; init; }
    public required string Password { get; init; }
}

public class LoginHandler(
    IUserRepository userRepository,
    ICryptService cryptService,
    ITokenService tokenService
)
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ICryptService _cryptService = cryptService;
    private readonly ITokenService _tokenService = tokenService;

    public async Task<OneOf<OkResult<LoginResult>, ErrResult<ERROR_CODES>>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await _userRepository.GetUserByAccount(request.Account, cancellationToken);
        if (user is null)
        {
            return Result.Err(ERROR_CODES.LOGIN_FAILED);
        }

        var isPwdValid = await _cryptService.Verify(
            request.Password,
            user.HashedPassword,
            cancellationToken
        );
        if (!isPwdValid)
        {
            return Result.Err(ERROR_CODES.LOGIN_FAILED);
        }

        var token = _tokenService.GenerateToken(new JwtPayload(user.Id.Value, user.UserName));
        return Result.Ok(new LoginResult { Token = token });
    }
}
