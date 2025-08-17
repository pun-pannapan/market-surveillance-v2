using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface ISecRepository<T> : IRepository<T> where T : IBaseModel
    {
    }
}
