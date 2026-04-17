namespace DMT.Web.Domain.Campaigns;

public sealed class Recipient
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
}
