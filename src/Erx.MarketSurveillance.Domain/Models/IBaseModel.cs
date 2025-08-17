using System;

namespace Erx.MarketSurveillance.Domain.Models
{
    public interface IBaseModel
    {
        string Id { get; set; }
        DateTime CreateDateTime { get; set; }
    }
}
