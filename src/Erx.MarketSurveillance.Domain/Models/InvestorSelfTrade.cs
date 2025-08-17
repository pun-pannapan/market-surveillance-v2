using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("self-trade")]
    public class InvestorSelfTrade : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }
        public string IpAddress { get; set; }
        public int TradeId { get; set; }
        public DateTime CreateDateTime { get; set; }
        public OrderDetail OrderBuyer { get; set; }
        public OrderDetail OrderSeller { get; set; }
        public TradeDetail TradeBuyer { get; set; }
        public TradeDetail TradeSeller { get; set; }
    }
}
