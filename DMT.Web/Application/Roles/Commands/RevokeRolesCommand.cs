namespace DMT.Web.Application.Roles.Commands;

public sealed record RevokeRolesCommand(IEnumerable<Guid> AccountIds, IEnumerable<Guid> RoleIds)
{
    public RevokeRolesCommand(Guid accountId, Guid roleId)
        : this([accountId], [roleId]) { }

    public RevokeRolesCommand(IEnumerable<Guid> accountIds, Guid roleId)
        : this(accountIds, [roleId]) { }

    public RevokeRolesCommand(Guid accountId, IEnumerable<Guid> roleIds)
        : this([accountId], roleIds) { }
}
