namespace DMT.Web.Application.Common.Results;

public readonly struct ValidationError(string? message = null)
{
    public string Message => message ?? "A validation error occurred.";
}
