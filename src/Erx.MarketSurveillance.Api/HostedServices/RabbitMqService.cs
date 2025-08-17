using Erx.MarketSurveillance.Api.Options;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using MediatR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Serilog;
using Serilog.Context;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace Erx.MarketSurveillance.Api.HostedServices
{
    public class RabbitMqService : BackgroundService
    {
        private readonly IModel _model;
        private readonly ILogger _logger;
        private readonly RabbitMqOption _rabbitMqOption;
        private readonly IMediator _mediator;
        private readonly IMarketSurveillanceConfiguration _configuration;

        private readonly ActionBlock<(ulong, string)> _messages;
        private readonly AsyncEventingBasicConsumer _consumer;

        private CancellationToken _cancellationToken;

        public RabbitMqService(
            IModel model,
            ILogger logger,
            IOptions<RabbitMqOption> rabbitMqOption,
            IMediator mediator,
            IMarketSurveillanceConfiguration configuration)
        {
            _model = model;
            _logger = logger;
            _mediator = mediator;
            _configuration = configuration;
            _rabbitMqOption = rabbitMqOption.Value;
            _consumer = new AsyncEventingBasicConsumer(_model);
            _messages = new ActionBlock<(ulong, string)>(ConsumeAsync,
                new ExecutionDataflowBlockOptions
                {
                    // Number of concurrent tasks.
                    MaxDegreeOfParallelism = _rabbitMqOption.TotalConsumers,
                    // Set to MaxDegreeOfParallelism to not buffer.
                    BoundedCapacity = _rabbitMqOption.MaxMessagesRead,
                    // Process once item per task.
                    MaxMessagesPerTask = _rabbitMqOption.MaxMessagesRead
                });
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_rabbitMqOption.Enable)
            {
                _logger.Warning("Queue not enabled");
                return;
            }
            _logger.Warning("Queue start");
            _cancellationToken = stoppingToken;
            _consumer.Received += ProduceAsync;
            _model.BasicConsume(queue: _rabbitMqOption.QueueName, autoAck: false, consumer: _consumer);
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task ProduceAsync(object sender, BasicDeliverEventArgs e)
        {
            try
            {
                var body = e.Body;
                var message = Encoding.UTF8.GetString(body.ToArray());
                var tradeData = JsonSerializer.Deserialize<TradeDataObject>(message);

                if (tradeData?.MessageType is not
                    ("Output_OrderState" or
                    "OMS_Output_OrderState" or
                    "OMS_Output_OrderTrade"))
                {
                    _model.BasicAck(e.DeliveryTag, false);
                    return;
                }

                switch (tradeData.MessageType)
                {
                    case "Output_OrderState": // OrderBook (Market Surveillance)
                        {
                            var remarketerOrderState = JsonSerializer.Deserialize<RemarketerOrderState>(tradeData.Object);
                            var accountIds = await _configuration.GetRemarketerAccountIdsAsync();
                            if (remarketerOrderState is null || accountIds.All(id => id != remarketerOrderState.AccountId))
                            {
                                _model.BasicAck(e.DeliveryTag, false);
                                return;
                            }
                            break;
                        }
                    case "OMS_Output_OrderState": // OrderBook
                        {
                            var orderState = JsonSerializer.Deserialize<OmsOrderState>(tradeData.Object);
                            var accountIds = await _configuration.GetRemarketerAccountIdsAsync();
                            if (orderState is null || accountIds.Any(id => id == orderState.AccountId))
                            {
                                _model.BasicAck(e.DeliveryTag, false);
                                return;
                            }
                            break;
                        }
                    case "OMS_Output_OrderTrade": // TradeBookProcessor
                        {
                            var orderState = JsonSerializer.Deserialize<OmsOrderTrade>(tradeData.Object);
                            var accountIds = await _configuration.GetRemarketerAccountIdsAsync();
                            if (orderState is null || accountIds.Any(id => id == orderState.AccountId))
                            {
                                _model.BasicAck(e.DeliveryTag, false);
                                return;
                            }
                            break;
                        }
                    default:
                        _model.BasicAck(e.DeliveryTag, false);
                        return;
                }

                while (!_messages.Post((e.DeliveryTag, message)))
                {
                    await Task.Delay(3000, _cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Market surveillance exception");
                _model.BasicAck(e.DeliveryTag, false);
            }
        }

        private async Task ConsumeAsync((ulong, string) e)
        {
            var (tag, message) = e;
            var stopwatch = Stopwatch.StartNew();
            try
            {
                LogContext.PushProperty("CorrelationId", Guid.NewGuid().ToString("N"));
                LogContext.PushProperty("Message", message);
                var tradeData = JsonSerializer.Deserialize<TradeDataObject>(message);

                if (tradeData is not null)
                {
                    switch (tradeData.MessageType)
                    {
                        case "Output_OrderState": // OrderBook for remarketer
                            var remarketerOrderState = JsonSerializer.Deserialize<RemarketerOrderState>(tradeData.Object);
                            var order = Map(remarketerOrderState);
                            await _mediator.Publish(order, _cancellationToken);
                            break;
                        case "OMS_Output_OrderState": // OrderBook
                            var orderState = JsonSerializer.Deserialize<OmsOrderState>(tradeData.Object);
                            switch (orderState?.StateChangedReason)
                            {
                                case ChangeReason.NewInputAccepted:
                                case ChangeReason.UserModified:
                                    var orderNotification = Map(orderState);
                                    await _mediator.Publish(orderNotification, _cancellationToken);
                                    break;
                                default:
                                    break;
                            }
                            break;
                        case "OMS_Output_OrderTrade": // TradeBookProcessor
                            var orderTrade = JsonSerializer.Deserialize<OmsOrderTrade>(tradeData.Object);
                            var tradeNotification = Map(orderTrade);
                            await _mediator.Publish(tradeNotification, _cancellationToken);
                            break;
                    }
                }
            }
            catch (JsonException ex)
            {
                stopwatch.Stop();
                _logger.Warning(ex, "Unable to parse JSON message: {Elapsed}", stopwatch.Elapsed);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.Error(ex, "Exception: {Message} {Elapsed}", ex.Message, stopwatch.Elapsed);
            }
            finally
            {
                _model.BasicAck(deliveryTag: tag, multiple: false);
            }
        }

        private OrderNotification Map(RemarketerOrderState order)
        {
            return new OrderNotification
            {
                Timestamp = order.Header.TimeStamp,
                AccountId = order.AccountId,
                DisplayQuantity = order.DisplayQuantity,
                ExecutedQuantity = order.ExecutedQuantity,
                InstrumentId = order.InstrumentId,
                IpAddress = "SOME VALUE",
                LimitPrice = order.LimitPrice,
                OrderId = order.OrderId,
                OrderType = Enum.Parse<OrderType>(order.OrderType, true),
                OriginalQuantity = order.OrigQuantity,
                RemainingQuantity = order.RemainingQuantity,
                Side = Enum.Parse<Side>(order.Side, true),
                State = Enum.Parse<State>(order.State, true),
                StateChangedReason = Enum.Parse<ChangeReason>(order.StateChangedReason, true)
            };
        }

        private OrderNotification Map(OmsOrderState order)
        {
            return new OrderNotification
            {
                Timestamp = order.Header.TimeStamp,
                AccountId = order.AccountId,
                InstrumentId = order.InstrumentId,
                LimitPrice = order.LimitPrice,
                OrderId = order.OrderId,
                OrderType = order.OrderType,
                Side = order.Side,
                State = order.State,
                StateChangedReason = order.StateChangedReason,
                IpAddress = order.IPAddress,
                DisplayQuantity = order.DisplayQuantity,
                OriginalQuantity = order.OrigQuantity,
                RemainingQuantity = order.RemainingQuantity,
                ExecutedQuantity = order.ExecutedQuantity
            };
        }

        private TradeNotification Map(OmsOrderTrade trade)
        {
            return new TradeNotification
            {
                AccountId = trade.AccountId,
                InstrumentId = trade.InstrumentId,
                Side = trade.Side,
                Timestamp = trade.Header.TimeStamp,
                Quantity = trade.Quantity,
                OrderId = trade.OrderId,
                Price = trade.Price,
                TradeId = trade.TradeId,
                ExecutionId = trade.ExecutionId
            };
        }

        public bool TryGetIpAddress(long orderIpAddress, out string ipAddress)
        {
            try
            {
                if (orderIpAddress == 0)
                {
                    ipAddress = default;
                    return false;
                }
                ipAddress = IPAddress.Parse(orderIpAddress.ToString()).ToString();
                return true;
            }
            catch (Exception)
            {
                ipAddress = null;
                return false;
            }
        }
    }
}
