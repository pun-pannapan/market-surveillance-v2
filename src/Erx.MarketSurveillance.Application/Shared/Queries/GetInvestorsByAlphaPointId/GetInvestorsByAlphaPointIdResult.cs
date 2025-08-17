using Erx.MarketSurveillance.Domain.Exchange;

namespace Erx.MarketSurveillance.Application.Shared.Queries.GetInvestorsByAlphaPointId
{
    public class GetInvestorsByAlphaPointIdResult
    {
        public int AlphaPointId { get; set; }
        public string OktaId { get; set; }
        public Investor Investor { get; set; }
    }
}
