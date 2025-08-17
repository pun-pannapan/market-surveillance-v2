using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Newtonsoft.Json.Converters;

namespace Erx.MarketSurveillance.Domain.Models
{
    public class TradeDetail
    {
        public long Timestamp { get; set; }
        public int AccountId { get; set; }
        public int InstrumentId { get; set; }
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public Side Side { get; set; }
        public decimal Quantity { get; set; }
        public int OrderId { get; set; }
        public decimal Price { get; set; }
        public int TradeId { get; set; }
    }
}
