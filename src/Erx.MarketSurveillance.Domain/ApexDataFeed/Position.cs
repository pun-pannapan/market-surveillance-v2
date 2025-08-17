namespace Erx.MarketSurveillance.Domain.ApexDataFeed
{
    public class Position
    {
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public int ProductId { get; set; }
        public string Symbol { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal Amount { get; set; }
    }
}
