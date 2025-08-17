using System.Collections.Generic;

namespace Erx.MarketSurveillance.Domain.DataTransferObjects
{
    public class EmailTemplate
    {
        public string ReportName { get; set; }
        public string Body { get; set; }
        public List<string> Headers { get; set; }
        public List<List<string>> Data { get; set; }
        public List<string> ToEmails { get; set; }
        public string FromEmail { get; set; }
        public string FromName { get; set; }
    }
}
