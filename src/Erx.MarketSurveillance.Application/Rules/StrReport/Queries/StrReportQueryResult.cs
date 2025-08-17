namespace Erx.MarketSurveillance.Application.Rules.StrReport.Queries
{
    public class StrReportQueryResult
    {
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int RiskLevel { get; set; }
        public decimal ThaiBahtBalance { get; set; }
        public decimal TokenBalance { get; set; }
        public decimal TotalAssetBalance { get; set; }
        public int Tier { get; set; }
    }
}
