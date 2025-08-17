using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Models;
using Erx.MarketSurveillance.Infrastructure.Options;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Serilog;

namespace Erx.MarketSurveillance.Infrastructure.Persistence
{
    internal class SecRepository<TBaseModel> :
       CosmosRepository<TBaseModel>,
       ISecRepository<TBaseModel> where TBaseModel : class, IBaseModel
    {
        public SecRepository(
            CosmosClient cosmosClient,
            IOptions<CosmosDbOption> cosmosDbOption,
            ILogger logger,
            IDateTimeProvider dateTimeProvider) :
            base(cosmosClient, cosmosDbOption, logger, dateTimeProvider)
        {
        }

        protected override string DatabaseName => "sec";
    }
}
