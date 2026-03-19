namespace DMT.Web.Application.Accounts.Commands;

public sealed record ProvisionAccountCommand
{
    public required string Uid { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string PersonaType { get; init; }
    public string? Rank { get; init; }
    public string? Service { get; init; }
    public required string Organization { get; init; }
    public string? Suborganization { get; init; }
    public string? Division { get; init; }
    public string? JobTitle { get; init; }
    public required string EmailAddress { get; init; }
    public string? PhoneNumber { get; init; }
}
