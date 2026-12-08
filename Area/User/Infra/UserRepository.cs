using Microsoft.EntityFrameworkCore;
using WebApi.Area.User.Domain;
using WebApi.Area.User.Application.Ports;
using WebApi.DB.Entity.Models;
using UserAggregate = WebApi.Area.User.Domain.User;
using UserId = WebApi.Area.User.Domain.UserId;

namespace WebApi.Area.User.Infra;

public class UserRepository(AppDbContext db) : IUserRepository
{
    private AppDbContext _db { get; } = db;

    public async Task<UserAggregate> Create(UserAggregate user)
    {
        await _db.Users.AddAsync(
            new UserEntity
            {
                Id = user.Id.Value,
                Account = user.Account,
                Password = user.HashedPassword,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
            }
        );

        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<UserAggregate?> GetUser(UserId userId)
    {
        var user = await _db.Users.Where(x => x.Id == userId.Value).FirstOrDefaultAsync();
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

    public async Task<UserAggregate?> GetUserByAccount(string account)
    {
        var user = await _db.Users.Where(x => x.Account == account).FirstOrDefaultAsync();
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

    public async Task<UserAggregate> Save(UserAggregate user)
    {
        var entity = await _db.Users.Where(x => x.Id == user.Id.Value).FirstOrDefaultAsync();
        if (entity is null)
        {
            throw new Exception($"User Id {user.Id.Value} is not found");
        }
        entity.Account = user.Account;
        entity.Password = user.HashedPassword;
        entity.UserName = user.UserName;
        await _db.SaveChangesAsync();

        return user;
    }
}
