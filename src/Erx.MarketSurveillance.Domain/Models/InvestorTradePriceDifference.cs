using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("trade-price-difference")]
    public class InvestorTradePriceDifference : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }

        public int ThresholdFrequency { get; set; }
        public decimal ThresholdPercentage { get; set; }
        public decimal DifferentPercentage { get; set; }
        public TradeDetail TradeCompare { get; set; }
        public TradeDetail TradeDetail { get; set; }
    }
}
