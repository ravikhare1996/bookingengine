using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;

namespace WebApi.Services;

// ASP.NET binds object-valued SSR fields as JsonElement. Newtonsoft otherwise
// serializes the CLR ValueKind property instead of the original supplier JSON.
public static class FlightSupplierJson
{
    public static string Serialize(object? value) => JsonConvert.SerializeObject(value,
        new JsonSerializerSettings { Converters = { new JsonElementWriter() } });

    private sealed class JsonElementWriter : Newtonsoft.Json.JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(JsonElement);
        public override bool CanRead => false;
        public override void WriteJson(JsonWriter writer, object? value, Newtonsoft.Json.JsonSerializer serializer)
        {
            var element = (JsonElement)value!;
            if (element.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null) writer.WriteNull();
            else JToken.Parse(element.GetRawText()).WriteTo(writer);
        }
        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue,
            Newtonsoft.Json.JsonSerializer serializer) => throw new NotSupportedException();
    }
}
