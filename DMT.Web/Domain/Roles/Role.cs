using DMT.Web.Domain.Accounts;

namespace DMT.Web.Domain.Roles;

public sealed class Role
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public ICollection<Account> Accounts { get; set; } = [];
}
