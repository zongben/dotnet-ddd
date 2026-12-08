using Microsoft.EntityFrameworkCore;
using WebApi.DB.Entity.Models;

namespace WebApi.DB.Entity;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasIndex(x => x.Account).IsUnique();
        });
    }
}
