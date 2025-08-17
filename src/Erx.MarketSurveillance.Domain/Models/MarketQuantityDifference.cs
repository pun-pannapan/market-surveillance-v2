using System;
using System.Collections.Generic;
using Erx.MarketSurveillance.Domain.Attributes;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("market-quantity-difference")]
    public class MarketQuantityDifference : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }

        public DateTime FromDateTime { get; set; }
        public DateTime ToDateTime { get; set; }
        public List<MarketQuantityDifferenceDetail> Details { get; set; }
    }
}
