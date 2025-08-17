using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Domain.ApexDataFeed;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IApexService
    {
        Task<List<Instrument>> GetInstrumentsAsync();
        Task<GetLevel1> GetLevel1Async(int instrumentId);
        Task<List<Position>> GetAccountPositionsAsync();
        Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds);
        Task<List<TradeVolume>> GetTradeVolumeByUtcDateAsync(DateTime fromDateUtc, DateTime toDateUtc);
        Task<List<NegativeBalance>> GetNegativeBalancesAsync();
    }
}
