using System;
using System.Text.Json;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Interfaces;
using StackExchange.Redis;

namespace Erx.MarketSurveillance.Infrastructure.Persistence
{
    internal class CacheDatabase : ICache
    {
        private readonly IDatabase _database;

        public CacheDatabase(IDatabase database)
        {
            _database = database;
        }

        public Task SetRecordAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            var json = JsonSerializer.Serialize(value);
            return _database.StringSetAsync(key, json, expiry);
        }

        public async Task<T> GetRecordAsync<T>(string key)
        {
            var json = await _database.StringGetAsync(key);
            return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json);
        }

        public async Task<T> GetRecordAsync<T>(string key, TimeSpan? expiry)
        {
            var model = await GetRecordAsync<T>(key);
            if (model is null)
            {
                return default;
            }

            expiry ??= TimeSpan.FromMinutes(60);
            await SetRecordAsync(key, model, expiry);
            return model;
        }

        public async Task<T> RemoveAsync<T>(string key)
        {
            var model = await GetRecordAsync<T>(key);
            await _database.KeyDeleteAsync(key);
            return model;
        }

        public Task<bool> KeyExistsAsync(string key)
        {
            return _database.KeyExistsAsync(key);
        }
    }
}
