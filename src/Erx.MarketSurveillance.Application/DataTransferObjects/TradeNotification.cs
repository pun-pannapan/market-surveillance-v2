using Erx.MarketSurveillance.Domain.ApexDataFeed;
using MediatR;

namespace Erx.MarketSurveillance.Application.DataTransferObjects
{
    public class TradeNotification : INotification
    {
        public long Timestamp { get; set; }
        public int AccountId { get; set; }
        public int InstrumentId { get; set; }
        public Side Side { get; set; }
        public decimal Quantity { get; set; }
        public int OrderId { get; set; }
        public decimal Price { get; set; }
        public int TradeId { get; set; }
        public int ExecutionId { get; set; }
    }
}
