namespace Erx.MarketSurveillance.Application.Options
{
    internal class InvestorDifferenceByPriceOptions
    {
        public int Timespan { get; set; }
        public int Frequency { get; set; }
        public decimal PriceDifferencePercentage { get; set; }
    }
}
