using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Domain.Attributes;
using System;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("investor-difference-by-price")]
    public class InvestorDifferenceByPrice : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }

        public decimal DifferencePercentage { get; set; }
        public int ThresholdFrequency { get; set; }
        public decimal ThresholdPercentage { get; set; }
        public int ThresholdTimespan { get; set; }
        public Side Side { get; set; }
        public OrderDetail OrderCompare { get; set; }
        public OrderDetail OrderDetail { get; set; }
    }
}
