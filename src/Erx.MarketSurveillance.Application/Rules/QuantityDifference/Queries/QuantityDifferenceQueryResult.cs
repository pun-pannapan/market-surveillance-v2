using System;

namespace Erx.MarketSurveillance.Application.Rules.QuantityDifference.Queries
{
    public class QuantityDifferenceQueryResult
    {
        public DateTime FromDateTime { get; set; }
        public DateTime ToDateTime { get; set; }
        public string Token { get; set; }
        public decimal FromQuantity { get; set; }
        public decimal ToQuantity { get; set; }
        public decimal ThresholdPercentageDifference { get; set; }
        public decimal PercentageDifference { get; set; }
    }
}
