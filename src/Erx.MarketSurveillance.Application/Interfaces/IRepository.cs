using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IRepository<TBaseModel> where TBaseModel : IBaseModel
    {
        Task<TBaseModel> GetEntityByIdAsync(string id, TimeSpan? expiry = null);
        Task<TBaseModel> GetEntityByIdAsync(string id, string partitionKey, TimeSpan? expiry = null);
        Task CreateEntityAsync(CancellationToken cancellationToken, params TBaseModel[] entities);
        Task UpdateEntityAsync(CancellationToken cancellationToken, params TBaseModel[] entities);
        Task DeleteAsync(string id, string partitionKey);

        Task<IQueryable<TBaseModel>> QueryDefinitionAsync(
            Func<IOrderedQueryable<TBaseModel>, IQueryable<TBaseModel>> predicate = null,
            CancellationToken cancellationToken = default);

        IAsyncEnumerable<List<TBaseModel>> QueryDefinitionAsyncEnumerable(
            Func<IOrderedQueryable<TBaseModel>, IQueryable<TBaseModel>> predicate = null,
            CancellationToken cancellationToken = default);
    }
}
