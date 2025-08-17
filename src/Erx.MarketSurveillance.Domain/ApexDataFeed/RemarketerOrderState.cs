namespace Erx.MarketSurveillance.Domain.ApexDataFeed
{
    public class RemarketerOrderState
    {
        public Header Header { get; set; }
        public int OrderId { get; set; }
        public int ClientOrderId { get; set; }
        public string OrderType { get; set; }
        public string Side { get; set; }
        public string StateChangedReason { get; set; }
        public string State { get; set; }
        public string LinkType { get; set; }
        public decimal RemainingQuantity { get; set; }
        public decimal DisplayQuantity { get; set; }
        public decimal LimitPrice { get; set; }
        public int AccountId { get; set; }
        public int InstrumentId { get; set; }
        public decimal StopPrice { get; set; }
        public decimal ReferencePrice { get; set; }
        public string PegPriceType { get; set; }
        public string TIF { get; set; }
        public int Reserved { get; set; }
        public int OrderExpirationDateTime { get; set; }
        public int OrderIdOCOPrevious { get; set; }
        public int OrderIdOCONext { get; set; }
        public decimal ExecutedQuantity { get; set; }
        public decimal GrossValueExecuted { get; set; }
        public int OrderStateRevision { get; set; }
        public int PegOffset { get; set; }
        public int PegLimitOffset { get; set; }
        public decimal OrigQuantity { get; set; }
        public long ReceiveTimeUtcTicks { get; set; }
        public string OrderFlag { get; set; }
        public decimal ShowSize { get; set; }
        public int CounterPartyId { get; set; }
        public int OriginalOrderId { get; set; }
        public int OriginalClOrdId { get; set; }
        public int EnteredBy { get; set; }
        public bool IsQuote { get; set; }
        public decimal InsideAsk { get; set; }
        public decimal InsideBid { get; set; }
        public decimal LastTradePrice { get; set; }
        public bool UseMargin { get; set; }
        public decimal InsideAskSize { get; set; }
        public decimal InsideBidSize { get; set; }
        public int LastUpdatedTimeTicks { get; set; }
        public decimal ExecutionValueAllowed { get; set; }
        public int ReferenceId { get; set; }
    }

    public class Header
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
}
