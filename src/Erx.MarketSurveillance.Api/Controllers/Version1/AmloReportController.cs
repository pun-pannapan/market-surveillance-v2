using Erx.MarketSurveillance.Application.Rules.AmloReport.Commands;
using Erx.MarketSurveillance.Application.Rules.AmloReport.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Api.Controllers.Version1
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class AmloReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AmloReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateDataAsync(CancellationToken token)
        {
            var result = await _mediator.Send(new UpdateAmloReportCommand(), token);

            return result ? Ok() : BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new SendAmloReportEmailCommand { DateTime = datetime }, token);

            return result ? Ok() : BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetReportAsync([FromQuery] string datetime, CancellationToken token)
        {
            return Ok(await _mediator.Send(new AmloReportQuery { DateTime = datetime }, token));
        }
    }
}
