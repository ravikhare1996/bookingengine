using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static class CertificationPayloadChecks
{
    public static void Run(string root)
    {
        var folders = Directory.GetDirectories(Path.Combine(root, "tbohoteltestcases"), "case-*").Order().ToArray();
        if (folders.Length != 8) throw new Exception("Expected all eight certification fixtures");
        foreach (var folder in folders)
        {
            var path = Directory.GetFiles(folder, "Book.request*.json").Single();
            var json = File.ReadAllText(path).Replace("[REDACTED-PAN]", "ABCDE1234F");
            using var reader = new JsonTextReader(new StringReader(json)) { FloatParseHandling = FloatParseHandling.Decimal };
            var actual = JObject.Load(reader);
            var request = actual.ToObject<HotelBookRequest>()!;
            request.NormalizeRooms();
            Validator.ValidateObject(request, new ValidationContext(request), true);
            var prebook = JsonConvert.DeserializeObject<PreBookResponse>(File.ReadAllText(Path.Combine(folder, "PreBook.response.json")))!;
            HotelBookingValidator.Validate(request, prebook.ValidationInfo);
            using var sentReader = new JsonTextReader(new StringReader(HotelBookingService.SerializeSupplierRequest(request))) { FloatParseHandling = FloatParseHandling.Decimal };
            var sent = JObject.Load(sentReader);
            // Domestic successful historical fixtures used Master. Preserve input
            // compatibility while comparing the documented normalized outbound title.
            foreach (var passenger in actual["HotelRoomsDetails"]!.SelectMany(r => r["HotelPassenger"]!))
                passenger["Title"] = HotelPassenger.CanonicalTitle((string?)passenger["Title"], (int)passenger["PaxType"]! == 2);
            foreach (var key in new[] { "BookingCode", "NetAmount", "GuestNationality", "IsVoucherBooking", "EndUserIp", "RequestedBookingMode", "ClientReferenceId", "HotelRoomsDetails" })
                if (!JToken.DeepEquals(actual[key], sent[key])) throw new Exception($"Backend changed successful fixture field {key}: {Path.GetFileName(folder)}");
            var result = HotelBookingService.ParseSupplierResponse(File.ReadAllText(Path.Combine(folder, "Book.response.json")));
            if (result.BookingId <= 0 || result.Status != BookingStatus.Confirmed) throw new Exception("Confirmed fixture parsing failed");
            var detailPath = Directory.GetFiles(folder, "GetBookingDetails.response*.json").Single();
            using var detailReader = new JsonTextReader(new StringReader(File.ReadAllText(detailPath))) { DateParseHandling = DateParseHandling.None };
            var detail = JObject.Load(detailReader)["GetBookingDetailResult"]!.ToObject<GetBookingDetailResponse>()!;
            if (detail.BookingId != result.BookingId) throw new Exception("Backend detail fixture mapping lost booking ID");
        }
        Console.WriteLine("All 8 successful certification payloads validated; critical fields match after documented title normalization.");
    }
}
