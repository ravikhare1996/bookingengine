using Microsoft.Extensions.Logging.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelDetail;
using WebApi.Models.HotelSearch;
using WebApi.PriceHint;
using WebApi.Repositories;
using WebApi.Services;

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
}
static HotelSearchRequest Request() => new()
{
    CityId = 130443, CheckIn = DateTime.UtcNow.Date.AddDays(7), CheckOut = DateTime.UtcNow.Date.AddDays(9),
    NoOfRooms = 1, GuestNationality = "IN", Rooms = new() { new() { Adults = 2 } }, PageSize = 2
};
var repo = new FakeRepo();
var boundary = Request();
boundary.NoOfRooms = 6;
boundary.Rooms = Enumerable.Range(0, 6).Select(_ => new PaxRoomRequest { Adults = 1 }).ToList();
Check(!HotelSearchValidation.Errors(boundary).Any(), "six-room search is accepted");
boundary.NoOfRooms = 7;
boundary.Rooms = Enumerable.Range(0, 7).Select(_ => new PaxRoomRequest { Adults = 1 }).ToList();
Check(HotelSearchValidation.Errors(boundary).Any(), "seven-room search is rejected (TBO max 6 rooms)");
var supplierPayload = JObject.Parse(JsonConvert.SerializeObject(new TboSearchRequest
{
    PaxRooms = Enumerable.Range(0, 6).Select(_ => new TboPaxRoom { Adults = 1 }).ToList()
}));
Check(supplierPayload["NoOfRooms"] == null && (int?)supplierPayload["Filters"]?["NoOfRooms"] == 0 && supplierPayload["PaxRooms"]!.Count() == 6,
    "TBO Search sends all 6 room occupancies under PaxRooms and NoOfRooms=0 under Filters only");
var legacySupplierPayload = JObject.Parse(JsonConvert.SerializeObject(new WebApi.Models.HotelAPi.GetHotelResultRequest
{ Filters = new WebApi.Models.HotelAPi.Filters { NoOfRooms = 0 } }));
Check(legacySupplierPayload["NoOfRooms"] == null && (int?)legacySupplierPayload["Filters"]?["NoOfRooms"] == 0,
    "Legacy TBO search route must not serialize a duplicate root NoOfRooms");
boundary.NoOfRooms = 7;
boundary.Rooms = Enumerable.Range(0, 7).Select(_ => new PaxRoomRequest { Adults = 1 }).ToList();
boundary.NoOfRooms = 6; boundary.Rooms.RemoveAt(6);
Check(!HotelSearchValidation.Errors(boundary).Any(), "six-room search accepted");
boundary.Rooms[0].Children = 1; boundary.Rooms[0].ChildrenAges = new() { 18 };
Check(HotelSearchValidation.Errors(boundary).Any(e => e.Contains("0 to 17")), "child age 18 rejected");
boundary.Rooms[0].ChildrenAges[0] = 17;
Check(!HotelSearchValidation.Errors(boundary).Any(), "child age 17 accepted for search");
var supplier = new FakeSupplier();
var service = new HotelSearchService(repo, supplier, NullLogger<HotelSearchService>.Instance);
var request = Request();
var result = await service.SearchAsync(request);
Check(supplier.Requests.Count == 3 && supplier.Requests.All(r => r.HotelCodes.Split(',').Length <= 100), "201 hotels searched in 100/100/1 batches");
Check(result.TotalCount == 201 && result.Hotels[0].HotelCode == 201 && result.HasMore, "global price order before pagination includes last batch");
Check(supplier.Requests.All(r => r.CheckIn == request.CheckIn.ToString("yyyy-MM-dd") && r.PaxRooms[0].Adults == 2 && r.GuestNationality == "IN"), "stay and occupancy propagated");
var maxRoomRequest = Request();
maxRoomRequest.NoOfRooms = 6;
maxRoomRequest.Rooms = Enumerable.Range(0, 6).Select(_ => new PaxRoomRequest { Adults = 1 }).ToList();
supplier.Requests.Clear();
await service.SearchAsync(maxRoomRequest);
Check(supplier.Requests.Count == 3 && supplier.Requests.All(r => r.PaxRooms.Count == 6 && r.Filters.NoOfRooms == 0),
    "search service forwards all 6 occupancies and TBO all-offers filter to every hotel batch");
var overCapRequest = Request();
overCapRequest.NoOfRooms = 7;
overCapRequest.Rooms = Enumerable.Range(0, 7).Select(_ => new PaxRoomRequest { Adults = 1 }).ToList();
try { await service.SearchAsync(overCapRequest); throw new Exception("7 rooms accepted"); }
catch (ArgumentException) { Console.WriteLine("PASS: 7 rooms rejected by search service"); }
supplier.Requests.Clear();
request.MinBudget = 5; request.MaxBudget = 6;
result = await service.SearchAsync(request);
Check(result.TotalCount == 201 && result.FilteredCount == 2 && result.Hotels.All(h => h.MinPrice >= 5 && h.MinPrice <= 6), "budget uses live prices and preserves universe count");
var calls = supplier.Requests.Count;
request.SearchId = result.SearchId; request.MinBudget = null; request.MaxBudget = null; request.Page = 2;
var nextPage = await service.SearchAsync(request);
Check(nextPage.SearchId == result.SearchId && supplier.Requests.Count == calls && nextPage.FilteredCount == 201, "filter/page changes reuse the same supplier snapshot");
request.CheckOut = request.CheckOut.AddDays(1);
try { await service.SearchAsync(request); throw new Exception("mismatched search identity accepted"); }
catch (ArgumentException) { Console.WriteLine("PASS: altered search identity rejected"); }
supplier.FailFirst = true; request = Request();
result = await service.SearchAsync(request);
Check(result.IsPartial && result.FailedBatchCount == 1 && result.TotalCount == 101, "partial failure marked explicitly");
supplier.FailAll = true;
try { await service.SearchAsync(request); throw new Exception("all failures were hidden"); }
catch (TboHotelSearchException) { Console.WriteLine("PASS: total supplier failure throws"); }
supplier.FailAll = false; supplier.FailFirst = false; supplier.Empty = true;
result = await service.SearchAsync(request);
Check(result.TotalCount == 0 && !result.IsPartial, "valid empty availability differs from failure");
repo.Empty = true;
calls = supplier.Requests.Count;
result = await service.SearchAsync(Request());
Check(result.SearchedHotelCount == 0 && supplier.Requests.Count == calls && result.Message!.Contains("hotel master sync"), "missing static hotels preserves actionable message without supplier calls");
var emptyRequest = Request(); emptyRequest.SearchId = result.SearchId;
result = await service.SearchAsync(emptyRequest);
Check(result.Message!.Contains("hotel master sync"), "cached empty search preserves static data diagnostic");
repo.Empty = false;
request.CheckOut = request.CheckIn;
Check(HotelSearchValidation.Errors(request).Any(), "invalid stay rejected");
request = Request(); request.Rooms[0].Children = 1;
Check(HotelSearchValidation.Errors(request).Any(), "child ages must match children");
request = Request(); request.NoOfRooms = 2;
Check(HotelSearchValidation.Errors(request).Any(), "room count mismatch rejected");
var room = JsonConvert.DeserializeObject<TboRoom>("""
{"Name":["First room","Second room"],"BookingCode":"example","TotalFare":100,"RecommendedSellingRate":"120","Supplements":[[{"Index":1,"Type":"AtProperty","Price":40,"Currency":"AED"}],[{"Index":2,"Type":"AtProperty","Price":20,"Currency":"AED"}]],"RoomPromotion":[["Breakfast"],["Parking"]]}
""")!;
Check(room.Name.Count == 2 && room.Supplements.Count == 2 && room.RoomPromotion.Count == 2, "multi-room names, nested supplements and promotions preserved");
Check(HotelSearchService.SellingPrice(room) == 120, "recommended minimum selling price respected");
var omittedCancellationCharge = JsonConvert.DeserializeObject<TboCancelPolicy>("""{"FromDate":"2026-12-10T00:00:00Z","ChargeType":"Fixed"}""");
var explicitFreeCancellation = JsonConvert.DeserializeObject<TboCancelPolicy>("""{"FromDate":"2026-12-10T00:00:00Z","ChargeType":"Fixed","CancellationCharge":0}""");
Check(omittedCancellationCharge?.CancellationCharge is null && explicitFreeCancellation?.CancellationCharge == 0,
    "an omitted cancellation charge stays unknown while an explicit zero remains free cancellation");
Check(System.Text.Json.JsonSerializer.Serialize(room).Contains("AtProperty"), "API JSON serializes supplement objects");
request = Request(); request.Rooms[0].ChildrenAges = null!;
Check(!HotelSearchValidation.Errors(request).Any(), "null child ages accepted when there are no children");
supplier.Empty = false;
result = await service.SearchAsync(request);
Check(result.TotalCount == 201, "adults-only search with null child ages saves offers without crashing");
Check(JsonConvert.DeserializeObject<WebApi.Models.HotelAPi.HotelItem>("{\"HotelRating\":\"All\"}")!.HotelRating == WebApi.Models.HotelAPi.HotelRating.All, "unrated static hotels deserialize");
Check(HotelReportDb.SafeFailure(new HttpRequestException("test", null, System.Net.HttpStatusCode.Forbidden)) == "SUPPLIER_HTTP_403", "hotel sync HTTP failures preserve the safe status code");
Check(HotelReportDb.SafeFailure(new HotelStaticApiException("SUPPLIER_STATUS_403")) == "SUPPLIER_STATUS_403", "hotel sync supplier rejections preserve the safe status code");
Check(HotelReportDb.SafeFailure(new InvalidOperationException("test")) == "SYNC_INVALID_DATA", "invalid supplier data is classified safely");
Check(HotelReportDb.FailureDiagnostic(new InvalidOperationException("private details")) == "Unexpected InvalidOperationException.", "hotel sync diagnostics expose safe exception types, not exception messages");
Console.WriteLine("All hotel search checks passed.");
ContractChecks.Run();
await PreBookChecks.RunAsync();

class FakeRepo : IHotelSearchRepository
{
    public bool Empty;
    public Task<List<HotelSearchResultDto>> GetCandidatesAsync(HotelSearchRequest r, CancellationToken ct = default) =>
        Task.FromResult(Enumerable.Range(1, Empty ? 0 : 201).Select(i => new HotelSearchResultDto { HotelCode = i, HotelName = "Hotel " + i, HotelRating = 4 }).ToList());
    public Task<List<LocationSearchResultDto>> SearchAsync(LocationSearchRequest r) => Task.FromResult(new List<LocationSearchResultDto>());
}
class FakeSupplier : ITboHotelSearchClient
{
    public System.Collections.Concurrent.ConcurrentBag<TboSearchRequest> Requests = new();
    public bool FailFirst, FailAll, Empty;
    public Task<TboSearchResponse> SearchAsync(TboSearchRequest r, CancellationToken ct = default)
    {
        Requests.Add(r);
        if (FailAll || (FailFirst && r.HotelCodes.Split(',')[0] == "1")) throw new HttpRequestException("test failure");
        return Task.FromResult(new TboSearchResponse
        {
            HotelResult = Empty ? new() : r.HotelCodes.Split(',').Select(long.Parse).Select(code => new TboSearchedHotel
            {
                HotelCode = code, Currency = "INR",
                Rooms = new() { new() { BookingCode = "code-" + code, TotalFare = 202 - code, Name = new() { "Double" } } }
            }).ToList()
        });
    }
}
