using Erx.MarketSurveillance.Application.Options;
using Microsoft.Extensions.DependencyInjection;

namespace Erx.MarketSurveillance.Application
{
    public static class ServiceConfiguration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddOptions<FrequentOrderOptions>().BindConfiguration("FrequentOrderOptions");
            services.AddOptions<InvestorDifferenceByPriceOptions>().BindConfiguration("InvestorDifferenceByPriceOptions");
            services.AddOptions<InvestorSplitOrderOptions>().BindConfiguration("InvestorSplitOrderOptions");
            services.AddOptions<InvestorTradePriceDifferenceOptions>().BindConfiguration("InvestorTradePriceDifferenceOptions");
            services.AddOptions<PriceDifferenceOptions>().BindConfiguration("PriceDifferenceOptions");
            services.AddOptions<QuantityDifferenceOptions>().BindConfiguration("QuantityDifferenceOptions");
            services.AddOptions<AmloReportOptions>().BindConfiguration("AmloReportOptions");

            return services;
        }
    }
}
