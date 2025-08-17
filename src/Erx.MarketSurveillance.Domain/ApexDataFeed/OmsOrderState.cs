using Newtonsoft.Json.Converters;
using System.Text.Json.Serialization;

namespace Erx.MarketSurveillance.Domain.ApexDataFeed
{
    public class OmsOrderState
    {
        public OrderStateHeader Header { get; set; }
        public int OrderId { get; set; }
        public long ClientOrderId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public OrderType OrderType { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public Side Side { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public State State { get; set; }
        public decimal RemainingQuantity { get; set; }
        public decimal DisplayQuantity { get; set; }
        public decimal LimitPrice { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public ChangeReason StateChangedReason { get; set; }
        public int AccountId { get; set; }
        public int SubAccountId { get; set; }
        public int InstrumentId { get; set; }
        public decimal StopPrice { get; set; }
        public decimal ReferencePrice { get; set; }
        public string PegPriceType { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(StringEnumConverter))]
        public TimeInForce TIF { get; set; }
        public int OrderExpirationDateTime { get; set; }
        public int OrderIdOCOPrevious { get; set; }
        public int OrderIdOCONext { get; set; }
        public decimal ExecutedQuantity { get; set; }
        public decimal GrossValueExecuted { get; set; }
        public int OrderStateRevision { get; set; }
        public decimal PegOffset { get; set; }
        public decimal PegLimitOffset { get; set; }
        public decimal OrigQuantity { get; set; }
        public long ReceiveTimeUtcTicks { get; set; }
        public string OrderFlag { get; set; }
        public int AdapterOrderId { get; set; }
        public decimal OrderFee { get; set; }
        public decimal OrderFeeProduct { get; set; }
        public string AdapterId { get; set; }
        public int AdapterSeqNo { get; set; }
        public int CounterPartyId { get; set; }
        public int OrigOrderId { get; set; }
        public int OrigClOrdId { get; set; }
        public int EnteredBy { get; set; }
        public bool IsQuote { get; set; }
        public decimal InsideAsk { get; set; }
        public decimal InsideBid { get; set; }
        public decimal LastTradePrice { get; set; }
        public decimal InsideAskSize { get; set; }
        public decimal InsideBidSize { get; set; }
        public decimal ExecutableValue { get; set; }
        public long LastUpdatedTimeTicks { get; set; }
        public int ReferenceId { get; set; }
        public bool UseMargin { get; set; }
        public string IPAddress { get; set; }
    }

    public class OrderStateHeader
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

    public enum ChangeReason
    {
        Unknown,
        NewInputAccepted,
        NewInputRejected,
        OtherRejected,
        Expired,
        Trade,
        SystemCanceled_NoMoreMarket,
        SystemCanceled_BelowMinimum,
        SystemCanceled_PriceCollar,
        SystemCanceled_MarginFailed,
        UserModified,
        SystemCanceled_MarketHalted
    }

    public enum State
    {
        Unknown,
        Working,
        Rejected,
        Canceled,
        Expired,
        FullyExecuted
    }

    public enum Side
    {
        Buy,
        Sell
    }

    public enum OrderType
    {
        Market,
        Limit,
        StopMarket,
        StopLimit,
        TrailingStopMarket,
        TrailingStopLimit
    }

    public enum TimeInForce
    {
        /// <summary>
        /// Error condition
        /// </summary>
        Unknown,
        /// <summary>
        /// good 'til canceled, the default
        /// </summary>
        GTC,
        /// <summary>
        /// execute as close to opening price as possible
        /// </summary>
        OPG,
        /// <summary>
        /// immediate or canceled
        /// </summary>
        IOC,
        /// <summary>
        /// fill-or-kill — fill immediately or kill immediately
        /// </summary>
        FOK,
        /// <summary>
        /// good 'til executed
        /// </summary>
        GTX,
        /// <summary>
        /// good 'til date
        /// </summary>
        GTD
    }
}
