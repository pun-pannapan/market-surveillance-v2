using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("self-trade-temp")]
    public class InvestorSelfTradeTemp : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        public OrderDetail OrderDetail { get; set; }
    }
}
