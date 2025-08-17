using Erx.MarketSurveillance.Domain.ApexDataFeed;
using MediatR;
using System;

namespace Erx.MarketSurveillance.Application.DataTransferObjects
{
    public class OrderNotification : INotification
    {
        public OrderType OrderType { get; set; }
        public int AccountId { get; set; }
        public int InstrumentId { get; set; }
        public decimal LimitPrice { get; set; }
        public long Timestamp { get; set; }
        public DateTime DateTime { get; set; }
        public ChangeReason StateChangedReason { get; set; }
        public State State { get; set; }
        public Side Side { get; set; }
        public int OrderId { get; set; }
        public string IpAddress { get; set; }
        public decimal DisplayQuantity { get; set; }
        public decimal OriginalQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
        public decimal ExecutedQuantity { get; set; }
    }
}
