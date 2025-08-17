using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("str-report-details")]
    public class StrReportDetail : IBaseModel
    {
        public string Id { get; set; }
        [PartitionKey]
        public string HeaderId { get; set; }
        public DateTime CreateDateTime { get; set; }
        public int AccountId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int RiskLevel { get; set; }
        public int Tier { get; set; }
        public decimal Token { get; set; }
        public decimal Fiat { get; set; }
        public decimal Total { get; set; }
    }
}