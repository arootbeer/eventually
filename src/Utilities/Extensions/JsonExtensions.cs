using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NodaTime;
using NodaTime.Serialization.SystemTextJson;

namespace Eventually.Utilities.Extensions
{
    public static class JsonExtensions
    {
        internal static readonly JsonSerializerOptions IndentOptions;
        internal static readonly JsonSerializerOptions FlattenOptions;

        static JsonExtensions()
        {
            IndentOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            };
            IndentOptions.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);

            FlattenOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = false
            };
            FlattenOptions.ConfigureForNodaTime(DateTimeZoneProviders.Tzdb);
        }
        public static object HydrateFrom(this Type destinationType, IDictionary<string, object> data)
        {
            return destinationType.HydrateFrom(data.ToJson(false));
        }
        
        public static object HydrateFrom(this Type destinationType, string json)
        {
            var result = JsonSerializer.Deserialize(json, destinationType, IndentOptions);
            
            return result;
        }
        
        public static string ToJson<T>(this T input, bool indent = true)
        {
            var json = JsonSerializer.Serialize(input, indent ? IndentOptions : FlattenOptions);

            return json;
        }
    }
}
