using DMT.Web.Domain.Common.Abstractions;
using DMT.Web.Domain.Roles;

namespace DMT.Web.Domain.Accounts;

public sealed class Account : ITimeStamped
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Uid { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string FullName => $"{FirstName} {LastName}";
    public required string PersonaType { get; set; }
    public string? Rank { get; set; }
    public string? Service { get; set; }
    public required string Organization { get; set; }
    public string? Suborganization { get; set; }
    public string? Division { get; set; }
    public string? JobTitle { get; set; }
    public required string EmailAddress { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedOn { get; set; } = DateTime.UtcNow;
    public ICollection<Role> Roles { get; set; } = [];

    public void Activate()
        => IsActive = true;

    public void Deactivate()
    {
        IsActive = false;
        Roles.Clear();
    }
}
