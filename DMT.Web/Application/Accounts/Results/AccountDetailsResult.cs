using DMT.Web.Application.Roles.Results;

namespace DMT.Web.Application.Accounts.Results;

public sealed class AccountDetailsResult
{
    public required AccountProfileResult Profile { get; set; }
    public required IReadOnlyList<RoleSummaryResult> Roles { get; set; }
}
