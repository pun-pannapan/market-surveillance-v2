using System.Text.Json.Serialization;
using Newtonsoft.Json.Converters;

namespace Erx.MarketSurveillance.Domain.ApexDataFeed
{
    public class OmsOrderTrade
    {
        public OrderTradeHeader Header { get; set; }
        public int ExecutionId { get; set; }
        public int TradeId { get; set; }
        public int AdapterTradeId { get; set; }
        public int OrderId { get; set; }
        public int AccountId { get; set; }
        public int SubAccountId { get; set; }
        public long ClientOrderId { get; set; }
        public int InstrumentId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public Side Side { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Value { get; set; }
        public long TradeTime { get; set; }
        public int CounterPartyId { get; set; }
        public int OrderTradeRevision { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public MakerTaker MakerTaker { get; set; }
        public string AdapterId { get; set; }
        public int AdapterSeqNo { get; set; }
        public decimal Fee { get; set; }
        public int FeeProduct { get; set; }
        public string OrderType { get; set; }
        public int OrderOriginator { get; set; }
        public decimal RemainingQuantity { get; set; }
        public bool IsQuote { get; set; }
        public int CounterPartyClientUserId { get; set; }
        public decimal InsideAsk { get; set; }
        public decimal InsideBid { get; set; }
        public decimal LastTradePrice { get; set; }
        public decimal InsideAskSize { get; set; }
        public decimal InsideBidSize { get; set; }
    }

    public class OrderTradeHeader
    {
        public int Size { get; set; }
        public int MessageType { get; set; }
        public int ClientSequenceId { get; set; }
        public int ClientUserId { get; set; }
        public int AssignedInputId { get; set; }
        public string Status { get; set; }
        public int ExchangeId { get; set; }
        public long TimeStamp { get; set; }
        public int RejectReason { get; set; }
    }

    public enum MakerTaker
    {
        Unknown,
        Maker,
        Taker
    }
}
