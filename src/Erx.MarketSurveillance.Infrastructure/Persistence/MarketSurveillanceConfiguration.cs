using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Infrastructure.Persistence
{
    internal class MarketSurveillanceConfiguration : IMarketSurveillanceConfiguration
    {
        private readonly IMarketSurveillanceRepository<Configuration> _repository;

        public MarketSurveillanceConfiguration(IMarketSurveillanceRepository<Configuration> repository)
        {
            _repository = repository;
        }

        public async Task<List<string>> GetTypeAsync()
        {
            var configQuery = await _repository.QueryDefinitionAsync();
            return configQuery.Select(e => e.Type).Distinct().ToList();
        }

        public async Task<List<Configuration>> GetAsync(string type)
        {
            var configQuery = await _repository.QueryDefinitionAsync(q => q.Where(e => e.Type == type && !e.IsDeleted));
            return configQuery.ToList();
        }

        public async Task CreateAsync(string type, string value, string description)
        {
            var config = new Configuration
            {
                Value = value,
                Description = description,
                Id = Guid.NewGuid().ToString("N"),
                IsDeleted = false,
                Type = type
            };

            await _repository.CreateEntityAsync(CancellationToken.None, config);
        }

        public async Task UpdateAsync(Configuration config)
        {
            var currentConfig = await _repository.GetEntityByIdAsync(config.Id, config.Type);
            if (currentConfig is null)
            {
                throw new NullReferenceException();
            }

            currentConfig.Description = config.Description;
            currentConfig.Value = config.Value;
            await _repository.UpdateEntityAsync(CancellationToken.None, currentConfig);
        }

        public async Task DeleteAsync(string id, string type)
        {
            var currentConfig = await _repository.GetEntityByIdAsync(id, type);
            if (currentConfig is null)
            {
                throw new NullReferenceException();
            }

            currentConfig.IsDeleted = true;
            await _repository.UpdateEntityAsync(CancellationToken.None, currentConfig);
        }

        public Task<List<string>> GetMarketSurveillanceToEmailsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<string> GetMarketSurveillanceFromEmailAsync()
        {
            throw new NotImplementedException();
        }

        public Task<string> GetMarketSurveillanceFromNameAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<decimal>> GetMarketSurveillanceStrTiersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<List<int>> GetRemarketerAccountIdsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
