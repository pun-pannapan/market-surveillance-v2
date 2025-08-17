using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Rules.InvestorSelfTrade.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.MarketSurveillance.Api.Controllers.Version1
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class InvestorSelfTradeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvestorSelfTradeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetReportAsync(
            [FromQuery] string fromDateTime,
            [FromQuery] string toDateTime,
            CancellationToken token)
        {
            var result = await _mediator.Send(new InvestorSelfTradeQuery
            {
                FromDateTime = fromDateTime,
                ToDateTime = toDateTime
            }, token);

            return Ok(result);
        }
    }
}
