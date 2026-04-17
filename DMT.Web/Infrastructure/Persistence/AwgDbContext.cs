using DMT.Web.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Infrastructure.Persistence;

public sealed class AwgDbContext(DbContextOptions<AwgDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
}
