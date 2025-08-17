using System;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface ICache
    {
        Task SetRecordAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task<T> GetRecordAsync<T>(string key);
        Task<T> GetRecordAsync<T>(string key, TimeSpan? expiry);
        Task<T> RemoveAsync<T>(string key);
        Task<bool> KeyExistsAsync(string key);
    }
}
