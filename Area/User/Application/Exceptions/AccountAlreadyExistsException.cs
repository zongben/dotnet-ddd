using System;

namespace WebApi.Area.User.Application.Exceptions;

public sealed class AccountAlreadyExistsException(string account)
    : Exception($"The account '{account}' already exists.") { }
