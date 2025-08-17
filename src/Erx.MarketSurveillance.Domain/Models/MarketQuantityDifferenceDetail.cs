namespace Erx.MarketSurveillance.Domain.Models
{
    public class MarketQuantityDifferenceDetail
    {
        public int InstrumentId { get; set; }
        public string InstrumentSymbol { get; set; }
        public int Product1Id { get; set; }
        public string Product1Symbol { get; set; }
        public int Product2Id { get; set; }
        public string Product2Symbol { get; set; }
        public decimal YesterdayVolume { get; set; }
        public decimal TodayVolume { get; set; }
        public decimal PercentageDifference { get; set; }
        public decimal ThresholdPercentageDifference { get; set; }
    }
}
