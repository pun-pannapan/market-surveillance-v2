using System.Threading.Tasks;
using Erx.MarketSurveillance.Domain.DataTransferObjects;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendTemplateEmailAsync(EmailTemplate template);
        Task<bool> SendTemplateEmailAsync(StrReportTemplate template);
    }
}
