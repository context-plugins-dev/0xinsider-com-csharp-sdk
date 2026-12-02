using System;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using XinsiderCom0.Webhooks;

namespace XinsiderCom0;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddXinsiderCom0Client(Action<XinsiderCom0ClientOptions>? configure = null)
        {
            services.AddHttpClient();
            services.AddSingleton(sp =>
            {
                var options = new XinsiderCom0ClientOptions
                {
                    TimeProvider = sp.GetService<TimeProvider>() ?? TimeProvider.System,
                };
                configure?.Invoke(options);
                options.Logging =
                    options.Logging with
                    {
                        LoggerFactory = options.Logging.LoggerFactory ?? sp.GetService<ILoggerFactory>()
                    };
                var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                var httpClient = httpClientFactory.CreateClient();
                return new XinsiderCom0Client(httpClient, options);
            });
            return services;
        }

        public IServiceCollection AddXinsiderCom0Webhooks()
        {
            services.AddSingleton(_ => new XinsiderCom0WebhookParser());
            return services;
        }
    }
}
