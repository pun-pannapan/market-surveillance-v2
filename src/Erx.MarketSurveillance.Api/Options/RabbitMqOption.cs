namespace Erx.MarketSurveillance.Api.Options
{
    public class RabbitMqOption
    {
        public string HostName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string QueueName { get; set; }
        public ushort PrefetchCount { get; set; }
        public bool Enable { get; set; }
        public int MaxMessagesRead { get; set; }
        public int TotalConsumers { get; set; }
    }
}
