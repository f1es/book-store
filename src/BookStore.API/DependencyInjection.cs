using BookStore.API.Options.Logging;
using BookStore.API.Validators;
using BookStore.Infrastructure.Database.Options;
using FluentValidation;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Sinks.OpenTelemetry;
using System.Reflection;

namespace BookStore.API;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureApiLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services
            .ConfigureOptions(configuration)
            .ConfigureSwagger()
            .ConfigureValidators()
            .ConfigureLogging();
    }

    private static IServiceCollection ConfigureOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.Section));
        services.Configure<LoggingOptions>(configuration.GetSection(LoggingOptions.Section));

        return services;
    }

    private static IServiceCollection ConfigureSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen();

        return services;
    }

    private static IServiceCollection ConfigureValidators(this IServiceCollection services)
    {
        //services.AddValidatorsFromAssemblies(Assembly.GetAssembly(typeof(string)));

        return services;
    }

    public static IServiceCollection ConfigureLogging(this IServiceCollection services)
    {
        services.AddSerilog((provider, options) =>
        {
            options.ReadFrom.Configuration(provider.GetRequiredService<IConfiguration>());
            options.WriteTo.Console();
            options.WriteTo.OpenTelemetry(options =>
            {
                var loggingOptions = provider.GetRequiredService<IOptions<LoggingOptions>>().Value;

                options.Endpoint = loggingOptions.OpenTelemetry.Endpoint;
                options.Protocol = OtlpProtocol.HttpProtobuf;
            });
        });

        return services;
    }
}
