namespace Erx.MarketSurveillance.Application.Options
{
    internal class FrequentOrderOptions
    {
        public int Timespan { get; set; }
        public int Frequency { get; set; }
        public int CancelWithinSeconds { get; set; }
    }
}
