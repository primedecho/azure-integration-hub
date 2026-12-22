using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Integration.Infrastructure.Observability;

public static class HubTelemetry
{
    public const string ActivitySourceName = "Integration.Hub";
    public const string MeterName = "Integration.Hub";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    public static readonly Meter Meter = new(MeterName);
}
