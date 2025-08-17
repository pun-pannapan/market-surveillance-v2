using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Serilog;

namespace Erx.MarketSurveillance.Infrastructure.Apex
{
    internal class ApexCacheService : IApexService
    {
        private readonly IApexService _apexService;
        private readonly ICache _cache;
        private readonly ILogger _logger;

        public ApexCacheService(IApexService apexService, ICache cache, ILogger logger)
        {
            _apexService = apexService;
            _cache = cache;
            _logger = logger;
        }

        public async Task<List<Instrument>> GetInstrumentsAsync()
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetInstrumentsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Instrument>>(key);
                return cached;
            }

            var value = await _apexService.GetInstrumentsAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public async Task<GetLevel1> GetLevel1Async(int instrumentId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetLevel1Async)}.{instrumentId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<GetLevel1>(key);
                return cached;
            }

            var value = await _apexService.GetLevel1Async(instrumentId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromSeconds(10));
            return value;
        }
        
        public async Task<List<NegativeBalance>> GetNegativeBalancesAsync()
        {
            return await _apexService.GetNegativeBalancesAsync();
        }

        public async Task<List<Position>> GetAccountPositionsAsync()
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetAccountPositionsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Position>>(key);
                return cached;
            }

            var value = await _apexService.GetAccountPositionsAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public async Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetAccountNamesDictionaryAsync)}";
            var value = new Dictionary<int, string>();
            if (await _cache.KeyExistsAsync(key))
            {
                value = await _cache.GetRecordAsync<Dictionary<int, string>>(key);
            }
            else
            {
                value = await _apexService.GetAccountNamesDictionaryAsync(accountIds);
                if (value is null) return default;

                await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            }

            var results = new Dictionary<int, string>();
            foreach (var accountId in accountIds)
            {
                if (!value.TryGetValue(accountId, out var id))
                {
                    continue;
                }

                results.TryAdd(accountId, id);
            }
            return results;
        }

        public Task<List<TradeVolume>> GetTradeVolumeByUtcDateAsync(DateTime fromDateUtc, DateTime toDateUtc) =>
            _apexService.GetTradeVolumeByUtcDateAsync(fromDateUtc, toDateUtc);
    }
}
