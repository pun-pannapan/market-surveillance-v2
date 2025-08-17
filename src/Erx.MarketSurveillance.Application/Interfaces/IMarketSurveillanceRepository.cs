using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IMarketSurveillanceRepository<T> : IRepository<T> where T : IBaseModel
    {
    }
}
