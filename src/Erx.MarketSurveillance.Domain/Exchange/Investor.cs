using System;
using Erx.MarketSurveillance.Domain.Attributes;
using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Domain.Exchange
{
    [ContainerName("investors")]
    public class Investor : ERX.Axis.Data.Entities.Investor, IBaseModel
    {
        public new string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
    }
}
