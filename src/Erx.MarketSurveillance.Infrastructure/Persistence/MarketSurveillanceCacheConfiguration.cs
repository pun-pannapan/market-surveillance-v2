using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Models;
using Serilog;

namespace Erx.MarketSurveillance.Infrastructure.Persistence
{
    internal class MarketSurveillanceCacheConfiguration : IMarketSurveillanceConfiguration
    {
        private readonly IMarketSurveillanceConfiguration _marketSurveillanceConfiguration;
        private readonly ICache _cache;
        private readonly ILogger _logger;

        public MarketSurveillanceCacheConfiguration(IMarketSurveillanceConfiguration marketSurveillanceConfiguration, ICache cache, ILogger logger)
        {
            _marketSurveillanceConfiguration = marketSurveillanceConfiguration;
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<string>> GetTypeAsync()
        {
            var key = $"{nameof(MarketSurveillanceCacheConfiguration)}.{nameof(GetTypeAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<string>>(key);
                return cached;
            }

            var query = await _marketSurveillanceConfiguration.GetTypeAsync();
            var config = query.ToList();
            var timespan = TimeSpan.FromMinutes(10);
            if (!config.Any())
            {
                _logger.Warning("Configuration type not found");
                timespan = TimeSpan.FromMinutes(5);
            }
            await _cache.SetRecordAsync(key, config, timespan);
            return config;
        }

        public async Task<List<Configuration>> GetAsync(string type)
        {
            var key = $"{nameof(MarketSurveillanceCacheConfiguration)}.{type}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Configuration>>(key);
                return cached;
            }

            var config = await _marketSurveillanceConfiguration.GetAsync(type);
            var timespan = TimeSpan.FromMinutes(10);
            if (config is null || !config.Any())
            {
                _logger.Warning("Configuration type not found: {Type}", type);
                timespan = TimeSpan.FromMinutes(5);
            }
            await _cache.SetRecordAsync(key, config?.AsEnumerable(), timespan);
            return config;
        }

        public async Task CreateAsync(string type, string value, string description)
        {
            await _marketSurveillanceConfiguration.CreateAsync(type, value, description);
            var key = $"{nameof(MarketSurveillanceCacheConfiguration)}.{type}";
            await _cache.RemoveAsync<IEnumerable<Configuration>>(key);
        }

        public async Task UpdateAsync(Configuration config)
        {
            await _marketSurveillanceConfiguration.UpdateAsync(config);
            var key = $"{nameof(MarketSurveillanceCacheConfiguration)}.{config.Type}";
            await _cache.RemoveAsync<IEnumerable<Configuration>>(key);
        }

        public async Task DeleteAsync(string id, string type)
        {
            await _marketSurveillanceConfiguration.DeleteAsync(id, type);
            var key = $"{nameof(MarketSurveillanceCacheConfiguration)}.{type}";
            await _cache.RemoveAsync<IEnumerable<Configuration>>(key);
        }

        public async Task<List<string>> GetMarketSurveillanceToEmailsAsync()
        {
            const string type = "MarketSurveillanceToEmails";
            return (await GetAsync(type)).Select(e => e.Value).ToList();
        }

        public async Task<string> GetMarketSurveillanceFromEmailAsync()
        {
            const string type = "MarketSurveillanceFromEmail";
            var query = await GetAsync(type);
            var email = query.FirstOrDefault();
            return email?.Value;
        }

        public async Task<string> GetMarketSurveillanceFromNameAsync()
        {
            const string type = "MarketSurveillanceFromName";
            var query = await GetAsync(type);
            var email = query.FirstOrDefault();
            return email?.Value;
        }

        public async Task<List<decimal>> GetMarketSurveillanceStrTiersAsync()
        {
            const string type = "MarketSurveillanceStrTier";
            var query = await GetAsync(type);
            var values = query.Select(e => decimal.TryParse(e.Value, out var value) ? value : 0)
                .OrderBy(e => e)
                .ToList();
            return values;
        }

        public async Task<List<int>> GetRemarketerAccountIdsAsync()
        {
            const string type = "MarketSurveillanceRemarketerIds";
            var query = await GetAsync(type);
            var values = query.Select(e => int.TryParse(e.Value, out var value) ? value : 0)
                .OrderBy(e => e)
                .ToList();
            return values;
        }
    }
}
