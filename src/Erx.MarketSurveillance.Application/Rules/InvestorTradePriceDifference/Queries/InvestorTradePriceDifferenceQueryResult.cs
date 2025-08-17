using System;
using System.Text.Json.Serialization;
using Erx.MarketSurveillance.Domain.ApexDataFeed;

namespace Erx.MarketSurveillance.Application.Rules.InvestorTradePriceDifference.Queries
{
    public class InvestorTradePriceDifferenceQueryResult
    {
        public DateTime DateTime { get; set; }
        public int TradeId { get; set; }
        public decimal TradePrice { get; set; }
        public string Token { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Side Side { get; set; }
        public decimal LastTradePrice { get; set; }
        public decimal PercentageDifference { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
    }
}
