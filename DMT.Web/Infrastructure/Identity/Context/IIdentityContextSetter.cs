namespace DMT.Web.Infrastructure.Identity.Context;

public interface IIdentityContextSetter
{
    void Set(Guid? accountId, IReadOnlyList<string> roles);
    void Clear();
}
