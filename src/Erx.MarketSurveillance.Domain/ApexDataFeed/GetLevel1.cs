namespace Erx.MarketSurveillance.Domain.ApexDataFeed
{
    public class GetLevel1
    {
        public int OMSId { get; set; }
        public int InstrumentId { get; set; }
        public decimal BestBid { get; set; }
        public decimal BestOffer { get; set; }
        public decimal LastTradedPx { get; set; }
        public decimal LastTradedQty { get; set; }
        public long LastTradeTime { get; set; }
        public decimal SessionOpen { get; set; }
        public decimal SessionHigh { get; set; }
        public decimal SessionLow { get; set; }
        public decimal SessionClose { get; set; }
        public decimal Volume { get; set; }
        public decimal CurrentDayVolume { get; set; }
        public decimal CurrentDayNotional { get; set; }
        public decimal CurrentDayNumTrades { get; set; }
        public decimal CurrentDayPxChange { get; set; }
        public decimal Rolling24HrVolume { get; set; }
        public decimal Rolling24HrNotional { get; set; }
        public decimal Rolling24NumTrades { get; set; }
        public decimal Rolling24HrPxChange { get; set; }
        public string TimeStamp { get; set; }
        public decimal BidQty { get; set; }
        public decimal AskQty { get; set; }
        public decimal BidOrderCt { get; set; }
        public decimal AskOrderCt { get; set; }
        public decimal Rolling24HrPxChangePercent { get; set; }
    }
}
