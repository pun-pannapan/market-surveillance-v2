using Erx.MarketSurveillance.Application.Rules.NegativeBalance.Commands;
using Erx.MarketSurveillance.Application.Rules.NegativeBalance.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Api.Controllers.Version1
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class NegativeBalanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public NegativeBalanceController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> SendEmailAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new SendNegativeBalanceEmailCommand
            {
                DateTime = datetime
            }, token);

            return result ? Ok() : BadRequest();
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateDataAsync(CancellationToken token)
        {
            var result = await _mediator.Send(new UpdateNegativeBalanceCommand(), token);

            return result ? Ok() : BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetReportAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new NegativeBalanceQuery
            {
                DateTime = datetime
            }, token);

            return Ok(result);
        }
    }
}
