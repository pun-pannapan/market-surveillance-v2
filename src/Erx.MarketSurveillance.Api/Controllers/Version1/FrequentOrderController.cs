using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Rules.FrequentOrder.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.MarketSurveillance.Api.Controllers.Version1
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class FrequentOrderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FrequentOrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetReportAsync(
            [FromQuery] string fromDateTime,
            [FromQuery] string toDateTime,
            CancellationToken token)
        {
            var result = await _mediator.Send(new FrequentOrderRuleQuery
            {
                FromDateTime = fromDateTime,
                ToDateTime = toDateTime
            }, token);

            return Ok(result);
        }
    }
}
