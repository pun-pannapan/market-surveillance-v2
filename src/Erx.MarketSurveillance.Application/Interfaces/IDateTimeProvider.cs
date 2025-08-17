using System;

namespace Erx.MarketSurveillance.Application.Interfaces
{
    public interface IDateTimeProvider
    {
        DateTime UtcNow { get; }
        DateTime ThaiTime { get; }
        DateTime ConvertTimestampToUtcDateTime(long ticks);
        DateTime ConvertTimestampToThaiDateTime(long ticks);
        DateTime Parse(string datetime);
    }
}
