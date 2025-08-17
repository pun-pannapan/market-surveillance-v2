namespace Erx.MarketSurveillance.Application.Rules.NegativeBalance.Queries
{
    public class NegativeBalanceQueryResult
    {
        public int OMSId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string Asset { get; set; }
        public decimal Balance { get; set; }
        public decimal Hold { get; set; }
        public decimal Available { get; set; }
        public decimal UsdValue { get; set; }
    }
}
