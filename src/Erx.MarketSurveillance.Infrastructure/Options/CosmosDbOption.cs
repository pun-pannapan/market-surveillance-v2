namespace Erx.MarketSurveillance.Infrastructure.Options
{
    public class CosmosDbOption
    {
        public int Throughput { get; set; }
        public bool Serverless { get; set; }
    }
}
