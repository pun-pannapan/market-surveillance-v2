using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("frequent-orders")]
    public class FrequentOrder : OrderDetail, IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }

        public int ThresholdFrequency { get; set; }
        public int ThresholdTimespan { get; set; }
        public bool IsCancelled { get; set; }
        public OrderDetail CancelOrder { get; set; }
    }
}
