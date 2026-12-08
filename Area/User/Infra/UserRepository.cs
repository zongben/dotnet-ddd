using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using WebApi.Area.User.Domain;
using WebApi.Area.User.Application.Ports;
using WebApi.Area.User.Application.Exceptions;
using WebApi.DB.Entity;
using WebApi.DB.Entity.Models;
using UserAggregate = WebApi.Area.User.Domain.User;
using UserId = WebApi.Area.User.Domain.UserId;

namespace WebApi.Area.User.Infra;

public class UserRepository(AppDbContext db) : IUserRepository
{
    private AppDbContext _db { get; } = db;

    public async Task<UserAggregate> Create(
        UserAggregate user,
        CancellationToken cancellationToken = default
    )
    {
        await _db.Users.AddAsync(
            new UserEntity
            {
                Id = user.Id.Value,
                Account = user.Account,
                Password = user.HashedPassword,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
            },
            cancellationToken
        );

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new AccountAlreadyExistsException(user.Account);
        }
        return user;
    }

    public async Task<UserAggregate?> GetUser(
        UserId userId,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(x => x.Id == userId.Value)
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return null;
        }
        return UserAggregate.Create(
            UserId.Create(user.Id),
            user.Account,
            user.Password,
            user.UserName
        );
    }

    public async Task<UserAggregate?> GetUserByAccount(
        string account,
        CancellationToken cancellationToken = default
    )
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(x => x.Account == account)
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null)
        {
            return null;
        }
        return UserAggregate.Create(
            UserId.Create(user.Id),
            user.Account,
            user.Password,
            user.UserName
        );
    }

    public async Task<UserAggregate> Save(
        UserAggregate user,
        CancellationToken cancellationToken = default
    )
    {
        var entity = await _db.Users
            .Where(x => x.Id == user.Id.Value)
            .FirstOrDefaultAsync(cancellationToken);
        if (entity is null)
        {
            throw new Exception($"User Id {user.Id.Value} is not found");
        }
        entity.Account = user.Account;
        entity.Password = user.HashedPassword;
        entity.UserName = user.UserName;
        await _db.SaveChangesAsync(cancellationToken);

        return user;
    }
}
