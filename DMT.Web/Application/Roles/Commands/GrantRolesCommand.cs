namespace DMT.Web.Application.Roles.Commands;

public sealed record GrantRolesCommand(IEnumerable<Guid> AccountIds, IEnumerable<Guid> RoleIds)
{
    public GrantRolesCommand(Guid accountId, Guid roleId)
        : this([accountId], [roleId]) { }

    public GrantRolesCommand(IEnumerable<Guid> accountIds, Guid roleId)
        : this(accountIds, [roleId]) { }

    public GrantRolesCommand(Guid accountId, IEnumerable<Guid> roleIds)
        : this([accountId], roleIds) { }
}
