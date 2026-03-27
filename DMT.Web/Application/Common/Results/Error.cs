namespace DMT.Web.Application.Common.Results;

public readonly struct Error(string? message = null)
{
    public string Message => message ?? $"An unexpected error occurred.";
}
