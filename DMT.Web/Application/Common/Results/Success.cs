namespace DMT.Web.Application.Common.Results;

public readonly struct Success(string? message = null)
{
    public string Message => message ?? $"Data saved successfully.";
}
