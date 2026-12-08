using System;

namespace WebApi.Area.User.Application.Exceptions;

public sealed class AccountAlreadyExistsException : Exception
{
    public AccountAlreadyExistsException(string account)
        : base($"The account '{account}' already exists.") { }
}
