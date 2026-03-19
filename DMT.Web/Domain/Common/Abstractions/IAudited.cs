using DMT.Web.Domain.Accounts;

namespace DMT.Web.Domain.Common.Abstractions;

public interface IAudited : ITimeStamped
{
    Guid CreatedById { get; set; }
    Account CreatedBy { get; }

    Guid ModifiedById { get; set; }
    Account ModifiedBy { get; }
}
