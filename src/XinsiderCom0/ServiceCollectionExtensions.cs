using System;
using System.Net.Http;
using System.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using XinsiderCom0.Webhooks;

namespace XinsiderCom0;

public static class ServiceCollectionExtensions
{
    public const string HttpClientName = nameof(XinsiderCom0Client);

    extension(IServiceCollection services)
    {
        public IHttpClientBuilder AddXinsiderCom0Client(Action<XinsiderCom0ClientOptions>? configure = null)
        {
            var httpClientBuilder = services.AddHttpClient(HttpClientName)
                .ConfigureHttpClient(static httpClient => httpClient.Timeout = Timeout.InfiniteTimeSpan)
                .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
            services.TryAddSingleton(sp =>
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
                var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient(HttpClientName);
                return new XinsiderCom0Client(httpClient, options);
            });
            return httpClientBuilder;
        }

        public IServiceCollection AddXinsiderCom0Webhooks()
        {
            services.AddSingleton(_ => new XinsiderCom0WebhookParser());
            return services;
        }
    }
}
