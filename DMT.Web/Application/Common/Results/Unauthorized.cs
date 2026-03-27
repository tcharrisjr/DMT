namespace DMT.Web.Application.Common.Results;

public readonly struct Unauthorized(string? message = null)
{
    public string Message => message ?? $"You are not authorized to perform this action.";
}
