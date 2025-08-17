namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface ICalculator
    {
        decimal PercentageDifference(decimal original, decimal value);
    }
}
