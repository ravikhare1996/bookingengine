using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Models.HotelSearch;

// TBO returns these collections either flat or grouped per room. Keep every item.
public class FlattenedListConverter<T> : JsonConverter<List<T>>
{
    public override List<T> ReadJson(JsonReader reader, Type objectType, List<T>? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var result = new List<T>();
        void Visit(JToken token)
        {
            if (token is JArray array) { foreach (var child in array) Visit(child); }
            else if (token.Type != JTokenType.Null)
            {
                var value = token.ToObject<T>(serializer);
                if (value != null) result.Add(value);
            }
        }
        Visit(JToken.Load(reader));
        return result;
    }
    public override bool CanWrite => false;
    public override void WriteJson(JsonWriter writer, List<T>? value, JsonSerializer serializer) => throw new NotSupportedException();
}
