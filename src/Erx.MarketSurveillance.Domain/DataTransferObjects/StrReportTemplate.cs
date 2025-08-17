using System.Collections.Generic;

namespace Erx.MarketSurveillance.Domain.DataTransferObjects
{
    public class StrReportTemplate
    {
        public string ReportName { get; set; }
        public List<Tier> Tiers { get; set; }
        public List<string> ToEmails { get; set; }
        public string FromEmail { get; set; }
        public string FromName { get; set; }
    }

    public class Tier
    {
        public string Id { get; set; }
        public string Count { get; set; }
        public string Min { get; set; }
        public string Max { get; set; }
        public StrReportTable Table { get; set; }
    }

    public class StrReportTable
    {
        public List<string> Headers { get; set; }
        public List<List<string>> Data { get; set; }
    }
}
