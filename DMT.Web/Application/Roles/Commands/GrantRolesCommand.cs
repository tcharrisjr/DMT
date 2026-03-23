namespace DMT.Web.Application.Roles.Commands;

public sealed class GrantRolesCommand(IEnumerable<Guid> accountIds, IEnumerable<Guid> roleIds)
{
    public IEnumerable<Guid> AccountIds { get; } = accountIds;
    public IEnumerable<Guid> RoleIds { get; } = roleIds;

    public GrantRolesCommand(Guid accountId, Guid roleId)
        : this([accountId], [roleId]) { }

    public GrantRolesCommand(IEnumerable<Guid> accountIds, Guid roleId)
        : this(accountIds, [roleId]) { }

    public GrantRolesCommand(Guid accountId, IEnumerable<Guid> roleIds)
        : this([accountId], roleIds) { }
}
