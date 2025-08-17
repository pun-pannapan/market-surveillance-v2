using Erx.MarketSurveillance.Domain.Enum;

namespace Erx.MarketSurveillance.Domain.Models.MySql
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int AccountId { get; set; }
        public string OktaId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Symbol { get; set; }
        public decimal Amount { get; set; }
        public long CreatedOnTicks { get; set; }
        public TransactionType TransactionType { get; set; }
    }
}
