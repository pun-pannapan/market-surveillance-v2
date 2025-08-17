using System;
using System.Text.Json.Serialization;
using Erx.MarketSurveillance.Domain.ApexDataFeed;

namespace Erx.MarketSurveillance.Application.Rules.PriceDifference.Queries
{
    public class PriceDifferenceQueryResult
    {
        public DateTime DateTime { get; set; }
        public string Token { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Side Side { get; set; }
        public decimal LastTradePrice { get; set; }
        public decimal OrderPrice { get; set; }
        public decimal PercentageDifference { get; set; }
    }
}
