namespace DMT.Web.Application.Telemetry.Results;

public sealed record MetricComparison(double Current, double Previous, double Range)
{
    public double Growth => Current - Previous;

    public string GrowthRate
    {
        get
        {
            if (Previous == 0)
                return "--%";

            double percent = Growth / Previous * 100;

            return Growth > 0
                ? $"+{percent:N0}%"
                : $"{percent:N0}%";
        }
    }

    public string CurrentFormatted => FormatValue(Current);

    public string PreviousFormatted => FormatValue(Previous);

    private static string FormatValue(double value)
    {
        if (value == Math.Floor(value))
            return value.ToString("N0");

        return value.ToString("N1");
    }
}
