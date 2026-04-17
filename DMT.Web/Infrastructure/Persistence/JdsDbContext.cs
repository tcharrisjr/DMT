using DMT.Web.Domain.Accounts;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Infrastructure.Persistence;

public sealed class JdsDbContext(DbContextOptions<JdsDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
}
