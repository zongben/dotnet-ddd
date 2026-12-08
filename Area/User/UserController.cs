using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Area.User.Application;
using WebApi.Area.User.Contract;
using WebApi.Filters;
using WebApi.Shared;

namespace WebApi.Area.User;

[AllowAnonymous]
public class UserController(LoginHandler loginHandler, RegisterHandler registerHandler)
    : ApiControllerBase
{
    [HttpPost("register")]
    [Validate<RegisterRequest>]
    public async Task<ActionResult> Register([FromBody] RegisterRequest req)
    {
        var command = new RegisterCommand
        {
            Account = req.Account,
            Password = req.Password,
            UserName = req.UserName,
        };
        var result = await registerHandler.Handle(command, HttpContext.RequestAborted);

        return result.Match<ActionResult>(
            (data) =>
            {
                return Ok(new OkResponse<RegisterResult>(data));
            },
            (err) =>
            {
                return Conflict(new ErrResponse(err, "account is used"));
            }
        );
    }

    [HttpPost("login")]
    [Validate<LoginRequest>]
    public async Task<ActionResult> Login([FromBody] LoginRequest req)
    {
        var command = new LoginCommand() { Account = req.Account, Password = req.Password };
        var result = await loginHandler.Handle(command, HttpContext.RequestAborted);

        return result.Match<ActionResult>(
            (data) =>
            {
                return Ok(new OkResponse<LoginResult>(data));
            },
            (err) =>
            {
                return Unauthorized(new ErrResponse(err, "account or password is wrong"));
            }
        );
    }
}
