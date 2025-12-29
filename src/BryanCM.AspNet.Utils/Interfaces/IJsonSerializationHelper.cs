using System.Text.Json;

namespace BryanCM.AspNet.Utils.Interfaces
{
    public interface IJsonSerializationHelper
    {
        /// <summary>
        /// Options pre-configured for Deserialization and Serialization
        /// </summary>
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            AllowTrailingCommas = true,
        };

        /// <summary>
        /// Deserializes a JSON String with the pre-configured options and returns it as a Object by a given type.
        /// </summary>
        /// <typeparam name="T">Type to be returned by the method.</typeparam>
        /// <param name="json">JSON String to be deserialized.</param>
        /// <returns>An Object with the provided type. Otherwise null because Malformed JSON String.</returns>
        T? Deserialize<T>(string json);

        /// <summary>
        /// Deserializes a JSON String with the pre-configured options and returns it as a Object by a given type.
        /// </summary>
        /// <typeparam name="T">Type to be returned by the method.</typeparam>
        /// <param name="json">JSON String to be deserialized.</param>
        /// <returns>An Object with the provided type. Otherwise null because Malformed JSON String.</returns>
        T? Deserialize<T>(string json, JsonSerializerOptions options);

        /// <summary>
        /// Serialize a given object and returns a JSON String by the given value.
        /// </summary>
        /// <param name="value">Any object to be serialized/converted to a JSON value.</param>
        /// <returns>A JSON value from the value provided.</returns>
        string Serialize(object value);

        /// <summary>
        /// Serialize a given object and returns a JSON String by the given value.
        /// </summary>
        /// <param name="value">Any object to be serialized/converted to a JSON value.</param>
        /// <returns>A JSON value from the value provided.</returns>
        string Serialize(object value, JsonSerializerOptions options);
    }
}
