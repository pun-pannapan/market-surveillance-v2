using System;
using System.Net.Http.Headers;
using Erx.MarketSurveillance.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erx.MarketSurveillance.Infrastructure
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<CosmosDbOption>().BindConfiguration("CosmosDb");
            services.AddOptions<SendGridOptions>().BindConfiguration("SendGrid");

            services.AddHttpClient("ApexService", c =>
            {
                var apexServiceUrl = configuration["Apex:Endpoint"];
                c.BaseAddress = new Uri(apexServiceUrl);
                c.DefaultRequestHeaders
                    .Accept
                    .Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            return services;
        }
    }
}
