using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Shared.Core.Messaging;

namespace Shared.MassTransit;

public static class MassTransitServiceRegistration
{
    public static IServiceCollection AddMassTransitMessaging(
        this IServiceCollection services,
        string host,
        ushort port,
        string virtualHost,
        string username,
        string password,
        Action<IBusRegistrationConfigurator>? configure = null)
    {
        services.AddMassTransit(x =>
        {
            configure?.Invoke(x);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(host, port, virtualHost, h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        services.Configure<MassTransitHostOptions>(o => o.WaitUntilStarted = true);
        
        return services;
    }
}
