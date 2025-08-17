using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IExchangeRepository<T> : IRepository<T> where T : IBaseModel
    {
    }
}
