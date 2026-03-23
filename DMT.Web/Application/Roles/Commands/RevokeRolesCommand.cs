namespace DMT.Web.Application.Roles.Commands;

public sealed class RevokeRolesCommand(IEnumerable<Guid> accountIds, IEnumerable<Guid> roleIds)
{
    public IEnumerable<Guid> AccountIds { get; init; } = accountIds;
    public IEnumerable<Guid> RoleIds { get; init; } = roleIds;

    public RevokeRolesCommand(Guid accountId, Guid roleId)
        : this([accountId], [roleId]) { }

    public RevokeRolesCommand(IEnumerable<Guid> accountIds, Guid roleId)
        : this(accountIds, [roleId]) { }

    public RevokeRolesCommand(Guid accountId, IEnumerable<Guid> roleIds)
        : this([accountId], roleIds) { }
}
