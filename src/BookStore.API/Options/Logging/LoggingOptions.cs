namespace BookStore.API.Options.Logging;

public sealed class LoggingOptions
{
    public const string Section = "Logging";

    public OpenTelemetry OpenTelemetry { get; set; } = default!;
}
