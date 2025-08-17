using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IMarketSurveillanceConfiguration
    {
        Task<List<string>> GetTypeAsync();
        Task<List<Configuration>> GetAsync(string type);
        Task CreateAsync(string type, string value, string description);
        Task UpdateAsync(Configuration config);
        Task DeleteAsync(string id, string type);
        Task<List<string>> GetMarketSurveillanceToEmailsAsync();
        Task<string> GetMarketSurveillanceFromEmailAsync();
        Task<string> GetMarketSurveillanceFromNameAsync();
        Task<List<decimal>> GetMarketSurveillanceStrTiersAsync();
        Task<List<int>> GetRemarketerAccountIdsAsync();
    }
}
