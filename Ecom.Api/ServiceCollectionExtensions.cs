using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using Ecom.Api.Common.Errors;
using Ecom.Api.Common.Localization;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.Api
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddMappings();
            services.AddControllers();
            services.AddProblemDetails();
            services.AddApiLocalization();
            services.AddExceptionHandler<GlobalExceptionHandler>(); // Global handler Custom

            return services;
        }

        public static IServiceCollection AddMappings(this IServiceCollection services)
        {
            var config = TypeAdapterConfig.GlobalSettings;
            config.Scan(
                Assembly.GetExecutingAssembly(),                  // Api mappings
                typeof(Application.ServiceCollectionExtensions).Assembly  // Application mappings  
            );

            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();
            return services;
        }

        public static IServiceCollection AddApiLocalization(this IServiceCollection services)
        {
            services.AddScoped<IErrorLocalizer, ResxErrorLocalizer>();
            services.AddLocalization();
            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new[]
                {
                    new CultureInfo("en"),
                    new CultureInfo("vi"),
                };

                options.DefaultRequestCulture = new RequestCulture("en");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;

                options.RequestCultureProviders = new List<IRequestCultureProvider>
                {
                    new QueryStringRequestCultureProvider { QueryStringKey = "lang" },
                    new CookieRequestCultureProvider(),
                    new AcceptLanguageHeaderRequestCultureProvider()
                };
            });
            return services;
        }

        public static IServiceCollection AddProblemDetails(this IServiceCollection services)
        {
            services.AddProblemDetails(options =>
            {
                options.CustomizeProblemDetails = ctx =>
                {
                    // This runs for ALL problem details responses

                    // Add traceId if not already added
                    if (!ctx.ProblemDetails.Extensions.ContainsKey("traceId"))
                    {
                        var traceId = Activity.Current?.Id ?? ctx.HttpContext.TraceIdentifier;
                        ctx.ProblemDetails.Extensions["traceId"] = traceId;
                    }
                    // Add request path if not already added
                    if (string.IsNullOrEmpty(ctx.ProblemDetails.Instance))
                    {
                        ctx.ProblemDetails.Instance =
                            $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
                    }

                    // Add timestamp if not already added
                    if (!ctx.ProblemDetails.Extensions.ContainsKey("timestamp"))
                    {
                        ctx.ProblemDetails.Extensions["timestamp"] = DateTime.UtcNow;
                    }
                };
            });

            services.Configure<ApiBehaviorOptions>(options =>
            {
                // Customize automatic model validation responses
                options.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "Validation Error",
                        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                        Detail = "One or more validation errors occurred",
                        Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}"
                    };

                    // Add custom extensions
                    problemDetails.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
                    problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

                    return new BadRequestObjectResult(problemDetails);
                };
            });
            return services;
        }
    }
}