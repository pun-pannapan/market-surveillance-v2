using AutoMapper;
using Erx.MarketSurveillance.Application.DataTransferObjects;
using Erx.MarketSurveillance.Application.Rules.AmloReport.Queries;
using Erx.MarketSurveillance.Application.Rules.FrequentOrder;
using Erx.MarketSurveillance.Application.Rules.NegativeBalance.Queries;
using Erx.MarketSurveillance.Domain.Models;

namespace Erx.MarketSurveillance.Application
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<OrderNotification, FrequentOrderRuleNotification>();
            CreateMap<FrequentOrderRuleNotification, FrequentOrder>();
            CreateMap<OrderNotification, OrderDetail>();
            CreateMap<TradeNotification, TradeDetail>();
            CreateMap<NegativeBalance, NegativeBalanceQueryResult>()
                .ForMember(result => result.Asset, i => i.MapFrom(e => e.Symbol));
            CreateMap<AmloReport, AmloReportQueryResult>();
        }
    }
}
