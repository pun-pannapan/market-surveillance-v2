using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Rules.QuantityDifference.Commands;
using Erx.MarketSurveillance.Application.Rules.QuantityDifference.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.MarketSurveillance.Api.Controllers.Version1
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class QuantityDifferenceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public QuantityDifferenceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailAsync([FromQuery] string datetime)
        {
            var result = await _mediator.Send(new SendQuantityDifferenceEmailCommand
            {
                DateTime = datetime
            });

            return result ? Ok() : BadRequest();
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateDataAsync([FromQuery] string datetime)
        {
            var result = await _mediator.Send(new UpdateQuantityDifferenceCommand
            {
                DateTime = datetime
            });

            return result ? Ok() : BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetReportAsync(
            [FromQuery] string fromDateTime,
            [FromQuery] string toDateTime,
            CancellationToken token)
        {
            var result = await _mediator.Send(new QuantityDifferenceQuery
            {
                FromDateTime = fromDateTime,
                ToDateTime = toDateTime
            }, token);

            return Ok(result);
        }
    }
}
