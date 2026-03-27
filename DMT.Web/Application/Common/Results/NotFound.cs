namespace DMT.Web.Application.Common.Results;

public readonly struct NotFound(string? message = null)
{
    public string Message => message ?? $"The requested resource was not found.";
}
