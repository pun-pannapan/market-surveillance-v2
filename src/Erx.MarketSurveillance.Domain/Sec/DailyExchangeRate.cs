using Erx.MarketSurveillance.Domain.Attributes;
using Erx.MarketSurveillance.Domain.Models;
using System;

namespace Erx.MarketSurveillance.Domain.Sec
{
    [ContainerName("dailyexchangerate")]
    public class DailyExchangeRate : IBaseModel
    {
        public string Symbol1 { get; set; }
        public string Symbol2 { get; set; }
        public decimal Rate { get; set; }
        public bool IsFromInternal { get; set; }
        [PartitionKey]
        public string ThaiDate { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}
