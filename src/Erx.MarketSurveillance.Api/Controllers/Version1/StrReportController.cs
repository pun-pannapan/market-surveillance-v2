using System.Threading;
using System.Threading.Tasks;
using Erx.MarketSurveillance.Application.Rules.StrReport.Commands;
using Erx.MarketSurveillance.Application.Rules.StrReport.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Erx.MarketSurveillance.Api.Controllers.Version1
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class StrReportController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StrReportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateDataAsync(CancellationToken token)
        {
            var result = await _mediator.Send(new UpdateStrReportCommand(), token);

            return result ? Ok() : BadRequest();
        }

        [HttpPost]
        public async Task<IActionResult> SendEmailAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new SendStrReportEmailCommand
            {
                DateTime = datetime
            }, token);
            return result ? Ok() : BadRequest();
        }

        [HttpGet]
        public async Task<IActionResult> GetReportAsync([FromQuery] string datetime, CancellationToken token)
        {
            var result = await _mediator.Send(new StrReportQuery
            {
                DateTime = datetime
            }, token);

            return Ok(result);
        }
    }
}
