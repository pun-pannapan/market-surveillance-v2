using Autofac;
using Erx.MarketSurveillance.Api.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Reflection;
using Module = Autofac.Module;

namespace Erx.MarketSurveillance.Api
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
                .AsImplementedInterfaces();

            builder.Register(e =>
            {
                var queueOption = e.Resolve<IOptions<RabbitMqOption>>().Value;
                var x = new ConnectionFactory
                {
                    UserName = queueOption.UserName,
                    Password = queueOption.Password,
                    HostName = "51.79.234.224", //51.79.234.224:5672
                    DispatchConsumersAsync = true,
                    Port = 5672
                };
                return x.CreateConnection();
            }).AsImplementedInterfaces().SingleInstance();

            builder.Register(e =>
            {
                var options = e.Resolve<IOptions<RabbitMqOption>>().Value;
                var connection = e.Resolve<IConnection>();
                var model = connection.CreateModel();
                model.BasicQos(0, options.PrefetchCount, false);
                return model;
            }).AsImplementedInterfaces().SingleInstance();

            builder.RegisterModule<Infrastructure.AutofacModule>();
        }
    }
}
