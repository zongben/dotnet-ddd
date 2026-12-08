using System;
using System.Collections.Generic;
using WebApi.Shared.Models;

namespace WebApi.Area.User.Domain;

public class UserId : ValueObject
{
    public string Value { get; }

    private UserId(string value)
    {
        Value = value;
    }

    public static UserId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("User id cannot be empty.", nameof(value));
        }

        return new UserId(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}

public class User : AggregateRoot<UserId>
{
    public string Account { get; private set; }
    public string UserName { get; private set; }
    public string HashedPassword { get; private set; }

    private User(UserId userId, string account, string hashedPassword, string userName)
        : base(userId)
    {
        Account = account;
        HashedPassword = hashedPassword;
        UserName = userName;
    }

    public static User Create(UserId userId, string account, string hashedPassword, string userName)
    {
        if (string.IsNullOrWhiteSpace(account))
        {
            throw new ArgumentException("Account cannot be empty.", nameof(account));
        }
        if (string.IsNullOrWhiteSpace(hashedPassword))
        {
            throw new ArgumentException("Hashed password cannot be empty.", nameof(hashedPassword));
        }
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new ArgumentException("User name cannot be empty.", nameof(userName));
        }

        return new User(userId, account, hashedPassword, userName);
    }
}
