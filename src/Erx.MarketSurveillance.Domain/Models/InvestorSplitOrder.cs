using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("split-orders")]
    public class InvestorSplitOrder : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }

        public int ThresholdQuantity { get; set; }
        public int ThresholdFrequency { get; set; }
        public TradeDetail TradeDetail { get; set; }
    }
}
