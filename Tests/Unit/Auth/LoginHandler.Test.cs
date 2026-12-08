using System.Threading;
using System.Threading.Tasks;
using Moq;
using WebApi.Area.User.Application;
using WebApi.Area.User.Application.Models;
using WebApi.Area.User.Application.Ports;
using WebApi.Area.User.Domain;
using Xunit;

namespace Tests.Unit.Auth;

public class LoginHandlerTest
{
    [Fact]
    public async Task UserNotFoundShouldFailed()
    {
        var userRepository = new Mock<IUserRepository>();
        userRepository
            .Setup(m => m.GetUserByAccount(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var cryptService = new Mock<ICryptService>();
        var tokenService = new Mock<ITokenService>();

        var loginHandler = new LoginHandler(
            userRepository.Object,
            cryptService.Object,
            tokenService.Object
        );

        var command = new LoginCommand { Account = "Account", Password = "Password" };

        var result = await loginHandler.Handle(command, CancellationToken.None);

        Assert.False(result.IsT0);
        Assert.True(result.IsT1);
        Assert.Equal(ERROR_CODES.LOGIN_FAILED, result.AsT1.Code);
    }

    [Fact]
    public async Task PasswordInvalidShouldFailed()
    {
        var user = User.Create(UserId.Create("user-id"), "account", "hashedPwd", "username");

        var userRepository = new Mock<IUserRepository>();
        userRepository
            .Setup(m => m.GetUserByAccount(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var cryptService = new Mock<ICryptService>();
        cryptService
            .Setup(m =>
                m.Verify(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(false);

        var tokenService = new Mock<ITokenService>();

        var loginHandler = new LoginHandler(
            userRepository.Object,
            cryptService.Object,
            tokenService.Object
        );

        var command = new LoginCommand
        {
            Account = It.IsAny<string>(),
            Password = "different_password",
        };

        var result = await loginHandler.Handle(command, CancellationToken.None);

        Assert.False(result.IsT0);
        Assert.True(result.IsT1);
        Assert.Equal(ERROR_CODES.LOGIN_FAILED, result.AsT1.Code);
    }

    [Fact]
    public async Task Success()
    {
        var user = User.Create(UserId.Create("user-id"), "account", "hashedPwd", "username");

        var userRepository = new Mock<IUserRepository>();
        userRepository
            .Setup(m => m.GetUserByAccount(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var cryptService = new Mock<ICryptService>();
        cryptService
            .Setup(m =>
                m.Verify(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(true);

        var tokenService = new Mock<ITokenService>();
        tokenService.Setup(m => m.GenerateToken(It.IsAny<JwtPayload>())).Returns("token");

        var loginHandler = new LoginHandler(
            userRepository.Object,
            cryptService.Object,
            tokenService.Object
        );

        var command = new LoginCommand { Account = It.IsAny<string>(), Password = "hashedPwd" };

        var result = await loginHandler.Handle(command, CancellationToken.None);

        Assert.True(result.IsT0);
        Assert.False(result.IsT1);
    }
}
