namespace Erx.MarketSurveillance.Infrastructure.Options
{
    public class SendGridOptions
    {
        public bool IsEnabled { get; set; }
        public string TemplateId { get; set; }
        public string StrTemplateId { get; set; }
        public string ToEmails { get; set; }
    }
}
