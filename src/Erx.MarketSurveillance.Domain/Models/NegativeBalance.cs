using Erx.MarketSurveillance.Domain.Attributes;
using System;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("negative-balance")]
    public class NegativeBalance : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }
        public DateTime CreateDateTime { get; set; }
        public int OMSId { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public int ProductId { get; set; }
        public string Symbol { get; set; }
        public decimal Balance { get; set; }
        public decimal Hold { get; set; }
        public decimal Available { get; set; }
        public decimal UsdValue { get; set; }
    }
}
