using System.Text.Json;
using Erx.MarketSurveillance.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace Erx.MarketSurveillance.Infrastructure.Services
{
    internal class JsonSerializer : IJsonSerializer
    {
        private readonly JsonSerializerOptions _options;

        public JsonSerializer(IOptions<JsonSerializerOptions> options)
        {
            _options = options.Value;
        }

        public string Serialize<T>(T value)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(value, _options);
            return json;
        }

        public T Deserialize<T>(string json)
        {
            var obj = System.Text.Json.JsonSerializer.Deserialize<T>(json, _options);
            return obj;
        }
    }
}
