using System;
using System.Globalization;
using Erx.MarketSurveillance.Application.Interfaces;

namespace Erx.MarketSurveillance.Infrastructure.Services
{
    internal class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
        public DateTime ThaiTime => UtcNow.AddHours(7);
        public DateTime ConvertTimestampToUtcDateTime(long ticks) => new(ticks);
        public DateTime ConvertTimestampToThaiDateTime(long ticks) => new DateTime(ticks).AddHours(7);

        public DateTime Parse(string datetime)
        {
            var result =
                DateTime.TryParseExact(datetime, new[] { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd" }, null, DateTimeStyles.None, out var dt)
                    ? dt
                    : default;

            return result;
        }
    }
}
