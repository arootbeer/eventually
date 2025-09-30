using System.Text.Json;
using Eventually.Utilities.Extensions;

namespace Eventually.Utilities.Serialization
{
    public static class Create<T>
    {
        public static T From(object dto) => FromJson(dto.ToJson(false));

        public static T FromJson(string json) => JsonSerializer.Deserialize<T>(json, JsonExtensions.IndentOptions);
    }
}