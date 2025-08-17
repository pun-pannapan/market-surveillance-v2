using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Attributes;
using Erx.MarketSurveillance.Domain.Models;
using Erx.MarketSurveillance.Infrastructure.Options;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Extensions.Options;
using Serilog;

namespace Erx.MarketSurveillance.Infrastructure.Persistence
{
    internal abstract class CosmosRepository<TBaseModel> : IRepository<TBaseModel> where TBaseModel : class, IBaseModel
    {
        private readonly CosmosClient _cosmosClient;
        private readonly CosmosDbOption _cosmosDbOption;
        private Container _container;
        private readonly ILogger _logger;
        private readonly IDateTimeProvider _dateTimeProvider;

        protected abstract string DatabaseName { get; }

        protected CosmosRepository(
            CosmosClient cosmosClient,
            IOptions<CosmosDbOption> cosmosDbOption,
            ILogger logger,
            IDateTimeProvider dateTimeProvider)
        {
            _cosmosClient = cosmosClient;
            _logger = logger;
            _dateTimeProvider = dateTimeProvider;
            _cosmosDbOption = cosmosDbOption.Value;
        }

        public async Task CreateEntityAsync(CancellationToken cancellationToken, params TBaseModel[] entities)
        {
            var container = await GetContainerAsync();

            foreach (var entity in entities)
            {
                entity.CreateDateTime = entity.CreateDateTime == DateTime.MinValue
                    ? _dateTimeProvider.UtcNow
                    : entity.CreateDateTime;
                await container.CreateItemAsync(entity, cancellationToken: cancellationToken);
            }
        }

        public Task<TBaseModel> GetEntityByIdAsync(string id, TimeSpan? expiry = null)
        {
            return GetEntityByIdAsync(id, id, expiry);
        }

        public async Task<TBaseModel> GetEntityByIdAsync(string id, string partitionKey, TimeSpan? expiry = null)
        {
            try
            {
                var container = await GetContainerAsync();
                var item = await container.ReadItemAsync<TBaseModel>(id, new PartitionKey(partitionKey));
                return item.Resource;
            }
            catch (CosmosException e)
            {
                return e.StatusCode switch
                {
                    HttpStatusCode.NotFound => default,
                    _ => throw e
                };
            }
        }

        public async Task UpdateEntityAsync(CancellationToken cancellationToken, params TBaseModel[] entities)
        {
            var container = await GetContainerAsync();

            foreach (var entity in entities)
            {
                await container.UpsertItemAsync(entity, cancellationToken: cancellationToken);
            }
        }

        public async Task DeleteAsync(string id, string partitionKey)
        {
            var container = await GetContainerAsync();
            await container.DeleteItemAsync<TBaseModel>(id, new PartitionKey(partitionKey));
        }

        public async IAsyncEnumerable<List<TBaseModel>> QueryDefinitionAsyncEnumerable(
            Func<IOrderedQueryable<TBaseModel>, IQueryable<TBaseModel>> predicate = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var container = await GetContainerAsync();
            var query = container.GetItemLinqQueryable<TBaseModel>(true);
            predicate ??= models => models.Select(e => e);
            var definition = predicate.Invoke(query).ToQueryDefinition();
            _logger.Information("Query: {Query}", definition.QueryText);
            var iterator = container.GetItemQueryIterator<TBaseModel>(definition);

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync(cancellationToken);
                _logger.Information("CosmosDB RequestCharge: {RequestCharge}", response.RequestCharge);
                var result = new List<TBaseModel>(response);
                yield return result;
            }
        }

        public async Task<IQueryable<TBaseModel>> QueryDefinitionAsync(
            Func<IOrderedQueryable<TBaseModel>, IQueryable<TBaseModel>> predicate = null,
            CancellationToken cancellationToken = default)
        {
            var result = new List<TBaseModel>();
            predicate ??= e => e.Select(f => f);
            await foreach (var items in QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                result.AddRange(items);
            }

            return result.AsQueryable();
        }

        private async Task<Container> GetContainerAsync()
        {
            if (_container is not null) return _container;

            var type = typeof(TBaseModel);
            var databaseResponse = _cosmosDbOption.Serverless
                ? await _cosmosClient.CreateDatabaseIfNotExistsAsync(DatabaseName)
                : await _cosmosClient.CreateDatabaseIfNotExistsAsync(DatabaseName, _cosmosDbOption.Throughput);
            var containerNameAttribute = (ContainerNameAttribute)type.GetCustomAttribute(typeof(ContainerNameAttribute));
            var containerName = containerNameAttribute is null ? type.Name.ToLowerInvariant() : containerNameAttribute.Name;
            var index = containerName.IndexOf("`", StringComparison.Ordinal);
            if (index > -1)
            {
                containerName = containerName[..index];
            }

            var partitionKey = GetPartitionKey();
            var containerResponse = await databaseResponse.Database.CreateContainerIfNotExistsAsync(containerName, partitionKey);
            _container = containerResponse.Container;
            return _container;
        }

        private static string GetPartitionKey()
        {
            var type = typeof(TBaseModel);
            var properties = type.GetProperties();
            var partitionKey = string.Empty;
            foreach (var propertyInfo in properties)
            {
                var pk = (PartitionKeyAttribute)propertyInfo.GetCustomAttribute(typeof(PartitionKeyAttribute));
                if (pk is null)
                {
                    continue;
                }

                partitionKey = propertyInfo.Name;
                partitionKey = partitionKey[..1].ToLowerInvariant() + partitionKey[1..];
                break;
            }

            return string.IsNullOrWhiteSpace(partitionKey) ? "/id" : $"/{partitionKey}";
        }
    }
}
