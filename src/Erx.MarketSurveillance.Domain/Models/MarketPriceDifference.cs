using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("market-price-difference")]
    public class MarketPriceDifference : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        public decimal PercentageDifference { get; set; }
        public decimal ThresholdPercentageDifference { get; set; }
        public int ThresholdTimespan { get; set; }
        public TradeDetail PreviousTrade { get; set; }
        public TradeDetail CurrentTrade { get; set; }
    }
}
