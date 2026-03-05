using Ecom.Application.Common.Behaviors;
using Ecom.Application.Features.Authentication.Common.Interfaces;
using Ecom.Application.Features.Authentication.Common.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Ecom.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);


        //DI Services
        services.AddScoped<IDeviceService, DeviceService>();


        return services;
    }
}