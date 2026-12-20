using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WebApi.Models.HotelAPi;

// Booking-detail suppliers return either a flat or room-grouped array.
// Keep the existing grouped public response shape and retain every supplement.
public sealed class BookingSupplementsConverter : JsonConverter<List<List<Supplement>>>
{
    public override List<List<Supplement>> ReadJson(JsonReader reader, Type objectType,
        List<List<Supplement>>? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var token = JToken.Load(reader);
        if (token.Type == JTokenType.Null) return new();
        if (token is not JArray array) throw new JsonSerializationException("Booking Supplements must be an array.");
        if (array.Count == 0) return new();
        if (array.All(t => t is JObject)) return new() { array.ToObject<List<Supplement>>(serializer)! };
        if (array.All(t => t is JArray)) return array.Select(t => t.ToObject<List<Supplement>>(serializer)!).ToList();
        throw new JsonSerializationException("Booking Supplements must contain objects or grouped arrays.");
    }

    public override bool CanWrite => false;
    public override void WriteJson(JsonWriter writer, List<List<Supplement>>? value, JsonSerializer serializer)
        => throw new NotSupportedException();
}
