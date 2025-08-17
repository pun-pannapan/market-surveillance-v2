using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Serilog;
using Serilog.Context;

namespace Erx.MarketSurveillance.Application.PipelineBehaviors
{
    public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly ILogger _logger;

        public LoggingBehaviour(ILogger logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var stopwatch = Stopwatch.StartNew();
            LogContext.PushProperty("Request", request, true);
            try
            {
                _logger.Information("Start handling {Type}", typeof(TRequest).Name);
                return await next();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                stopwatch.Stop();
                _logger.Information("Completed handling {Type} - {Elapsed}", typeof(TRequest).Name, stopwatch.Elapsed);
            }
        }
    }
}
