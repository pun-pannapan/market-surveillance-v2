using Erx.MarketSurveillance.Domain.Models.MySql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IMySqlRepository
    {
        Task<IEnumerable<Transaction>> GetDailyDepositsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<IEnumerable<Transaction>> GetDailyTransfersAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
        Task<IEnumerable<Transaction>> GetDailyWithdrawsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc);
    }
}
