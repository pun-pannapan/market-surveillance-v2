namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IJsonSerializer
    {
        string Serialize<T>(T value);
        T Deserialize<T>(string json);
    }
}
