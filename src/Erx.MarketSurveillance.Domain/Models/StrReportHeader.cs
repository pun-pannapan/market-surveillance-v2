using System;
using System.Collections.Generic;
using Erx.MarketSurveillance.Domain.Attributes;
using Newtonsoft.Json;

namespace Erx.MarketSurveillance.Domain.Models
{
    [ContainerName("str-report-headers")]
    public class StrReportHeader : IBaseModel
    {
        public string Id { get; set; }
        public DateTime CreateDateTime { get; set; }
        [PartitionKey]
        public string ReportDate { get; set; }

        public decimal Min { get; set; }
        public decimal? Max { get; set; }

        [JsonIgnore]
        public List<StrReportDetail> Details { get; set; }
    }
}
