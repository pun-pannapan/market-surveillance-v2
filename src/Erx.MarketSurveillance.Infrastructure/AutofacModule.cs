using Autofac;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Infrastructure.Apex;
using Erx.MarketSurveillance.Infrastructure.Persistence;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using SendGrid;
using StackExchange.Redis;
using System.Reflection;
using System.Security.Authentication;
using Module = Autofac.Module;

namespace Erx.MarketSurveillance.Infrastructure
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
                .AsImplementedInterfaces();

            builder.RegisterModule<Application.AutofacModule>();

            builder.RegisterDecorator<ApexCacheService, IApexService>();

            builder.RegisterDecorator<MarketSurveillanceCacheConfiguration, IMarketSurveillanceConfiguration>();

            builder.RegisterGeneric(typeof(MarketSurveillanceRepository<>)).AsImplementedInterfaces();

            builder.RegisterGeneric(typeof(ExchangeRepository<>)).AsImplementedInterfaces();

            builder.RegisterGeneric(typeof(SecRepository<>)).AsImplementedInterfaces();

            builder.Register(e =>
            {
                var config = e.Resolve<IConfiguration>();
                var apiKey = config["SendGrid:ApiKey"];
                return new SendGridClient(apiKey);
            }).AsImplementedInterfaces();

            builder.Register(e =>
            {
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("Redis");
                var connection = ConnectionMultiplexer.Connect(connectionString, options =>
                {
                    options.ConnectRetry = 10;
                    options.ConnectTimeout = 20000;
                    options.AsyncTimeout = 20000;
                    options.SslProtocols = SslProtocols.Tls12;
                    options.SyncTimeout = 20000;
                });
                return connection;
            }).AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var multiplexer = e.Resolve<IConnectionMultiplexer>();
                return multiplexer.GetDatabase();
            }).AsImplementedInterfaces().InstancePerLifetimeScope();

            builder.Register(e =>
            {
                var options = new CosmosClientOptions
                {
                    SerializerOptions = new CosmosSerializationOptions
                    {
                        PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                    },
                    ConnectionMode = ConnectionMode.Direct
                };
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("CosmosDb");
                return new CosmosClient(connectionString, options);
            }).AsSelf().AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var connectionString = e.Resolve<IConfiguration>().GetConnectionString("MySql");
                return new MySqlConnection(connectionString);
            }).AsSelf().AsImplementedInterfaces();
        }
    }
}
