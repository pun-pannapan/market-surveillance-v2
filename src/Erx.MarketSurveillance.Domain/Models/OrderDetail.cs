using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Newtonsoft.Json.Converters;

namespace Erx.MarketSurveillance.Domain.Models
{
    public class OrderDetail
    {
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public OrderType OrderType { get; set; }
        public int AccountId { get; set; }
        public int InstrumentId { get; set; }
        public decimal LimitPrice { get; set; }
        public long Timestamp { get; set; }
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public ChangeReason StateChangedReason { get; set; }
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public State State { get; set; }
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public Side Side { get; set; }
        public int OrderId { get; set; }
        public string IpAddress { get; set; }
        public decimal DisplayQuantity { get; set; }
        public decimal OriginalQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
        public decimal ExecutedQuantity { get; set; }
    }
}
