using BryanCM.AspNet.Utils.Interfaces;
using System.Text.Json;

namespace BryanCM.AspNet.Utils.Helpers
{
    internal class JsonSerializationHelper : IJsonSerializationHelper
    {
        public T? Deserialize<T>(string json)
            => JsonSerializer.Deserialize<T>(json, IJsonSerializationHelper.Options);

        public T? Deserialize<T>(string json, JsonSerializerOptions options)
            => JsonSerializer.Deserialize<T>(json, options);

        public string Serialize(object value)
            => JsonSerializer.Serialize(value);

        public string Serialize(object value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(value, options: options);
    }
}
