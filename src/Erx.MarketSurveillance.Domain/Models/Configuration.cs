using System;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    public class Configuration : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }

        [PartitionKey]
        public string Type { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }
    }
}
