using System;
using System.Text.Json.Serialization;
using Erx.MarketSurveillance.Domain.ApexDataFeed;

namespace Erx.MarketSurveillance.Application.Rules.InvestorDifferenceByPrice.Queries
{
    public class InvestorDifferenceByPriceQueryResult
    {
        public DateTime DateTime { get; set; }
        public int OrderId { get; set; }
        public string Token { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Side Side { get; set; }
    }
}
