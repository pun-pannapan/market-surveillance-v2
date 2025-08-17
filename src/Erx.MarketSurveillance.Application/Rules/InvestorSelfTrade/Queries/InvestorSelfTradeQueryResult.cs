using System;

namespace Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade.Queries
{
    public class InvestorSelfTradeQueryResult
    {
        public DateTime DateTime { get; set; }
        public int TradeId { get; set; }
        public string Token { get; set; }
        public TraderInformation Buyer { get; set; }
        public TraderInformation Seller { get; set; }
    }
}
