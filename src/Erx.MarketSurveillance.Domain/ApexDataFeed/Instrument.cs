using System;

namespace Erx.MarketSurveillance.Domain.ApexDataFeed
{
    public class Instrument
    {
        public int OMSId { get; set; }
        public int InstrumentId { get; set; }
        public string Symbol { get; set; }
        public int Product1 { get; set; }
        public string Product1Symbol { get; set; }
        public int Product2 { get; set; }
        public string Product2Symbol { get; set; }
        public string InstrumentType { get; set; }
        public int VenueInstrumentId { get; set; }
        public int VenueId { get; set; }
        public int SortIndex { get; set; }
        public string SessionStatus { get; set; }
        public string PreviousSessionStatus { get; set; }
        public DateTime SessionStatusDateTime { get; set; }
        public bool SelfTradePrevention { get; set; }
        public decimal QuantityIncrement { get; set; }
        public decimal PriceIncrement { get; set; }
        public decimal MinimumQuantity { get; set; }
        public decimal MinimumPrice { get; set; }
        public string VenueSymbol { get; set; }
        public bool IsDisable { get; set; }
        public int MasterDataId { get; set; }
        public decimal PriceCollarThreshold { get; set; }
        public decimal PriceCollarPercent { get; set; }
        public bool PriceCollarEnabled { get; set; }
        public decimal PriceFloorLimit { get; set; }
        public bool PriceFloorLimitEnabled { get; set; }
        public decimal PriceCeilingLimit { get; set; }
        public bool PriceCeilingLimitEnabled { get; set; }
        public bool CreateWithMarketRunning { get; set; }
        public bool AllowOnlyMarketMakerCounterParty { get; set; }
        public decimal PriceCollarIndexDifference { get; set; }
        public bool PriceCollarConvertToOtcEnabled { get; set; }
        public int PriceCollarConvertToOtcClientUserId { get; set; }
        public int PriceCollarConvertToOtcAccountId { get; set; }
        public decimal PriceCollarConvertToOtcThreshold { get; set; }
        public decimal OtcConvertSizeThreshold { get; set; }
        public bool OtcConvertSizeEnabled { get; set; }
        public bool OtcTradesPublic { get; set; }
        public int PriceTier { get; set; }
    }
}
