using Serilog;
using Serilog.Events;

namespace BookStore.API.Extensions;

public static class WebApplicationExtensions
{
    private const int _warningThresholdTimeMs = 750;

    public static void UseHttpLogger(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            var defaultGetLevel = options.GetLevel;

            options.GetLevel = (httpContext, elapsedMs, ex) =>
            {
                var level = defaultGetLevel(httpContext, elapsedMs, ex);

                if (level >= LogEventLevel.Warning)
                {
                    return level;
                }

                if (elapsedMs > _warningThresholdTimeMs)
                {
                    return LogEventLevel.Warning;
                }

                return level;
            };
        });
    }
}
