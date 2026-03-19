namespace DMT.Web.Domain.Accounts;

public static class ServiceTypeExtensions
{
    public static string GetDisplayName(this string serviceType)
    {
        return serviceType switch
        {
            "A" => "Army",
            "D" => "DoD",
            "E" => "Coast Guard",
            "F" => "Air Force",
            "M" => "Marines",
            "N" => "Navy",
            _ => serviceType
        };
    }
}
