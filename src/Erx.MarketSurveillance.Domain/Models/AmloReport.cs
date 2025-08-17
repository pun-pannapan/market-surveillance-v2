using Erx.MarketSurveillance.Domain.Attributes;
using Erx.MarketSurveillance.Domain.Enum;
using System;
using System.Text.Json.Serialization;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("amlo-report")]
    public class AmloReport : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int AccountId { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public int AssetId { get; set; }
        public string AssetName { get; set; }
        public string Symbol { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public int TransactionNumber { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public TransactionType TransactionType { get; set; }
    }
}
