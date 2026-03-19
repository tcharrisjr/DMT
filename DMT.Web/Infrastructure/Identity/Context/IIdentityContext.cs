namespace DMT.Web.Infrastructure.Identity.Context;

public interface IIdentityContext
{
    Guid? AccountId { get; }
    IReadOnlyList<string> Roles { get; }
}

public sealed class IdentityContext : IIdentityContext, IIdentityContextSetter
{
    private static readonly AsyncLocal<AmbientUser?> _ambientUser = new();

    public Guid? AccountId => _ambientUser.Value?.AccountId;
    public IReadOnlyList<string> Roles => _ambientUser.Value?.Roles ?? [];

    void IIdentityContextSetter.Set(Guid? accountId, IReadOnlyList<string> roles)
        => _ambientUser.Value = new AmbientUser(accountId, roles);

    void IIdentityContextSetter.Clear()
        => _ambientUser.Value = null;

    private sealed record AmbientUser(Guid? AccountId, IReadOnlyList<string> Roles);
}
