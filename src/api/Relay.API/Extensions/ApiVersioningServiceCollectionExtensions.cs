using Asp.Versioning;

namespace Relay.API.Extensions;

public static class ApiVersioningServiceCollectionExtensions {
    public static IServiceCollection AddApiVersioningConfiguration(this IServiceCollection services) {
        ArgumentNullException.ThrowIfNull(services);

        services.AddApiVersioning(options => {
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = false;
            options.ReportApiVersions = true;
        })
        .AddMvc()
        .AddApiExplorer(options => {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        })
        .AddOpenApi();

        return services;
    }
}
