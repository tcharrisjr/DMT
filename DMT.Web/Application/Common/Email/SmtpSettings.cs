namespace DMT.Web.Application.Common.Email;

public sealed record SmtpSettings
{
    public required string Host { get; init; }
    public int Port { get; init; } = 25;
    public required string FromAddress { get; init; }
    public required string FromName { get; init; }
}
