using System.Net;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using WebApi.Services;
using WebApi.Repositories;

static class BookingDetailChecks
{
    public static async Task RunAsync()
    {
        foreach (var supplements in new[] { "[]", "null", "[{\"Price\":20,\"Currency\":\"AED\"}]", "[[{\"Price\":20,\"Currency\":\"AED\"}]]" })
        {
            var room = Newtonsoft.Json.JsonConvert.DeserializeObject<BookingDetailRoom>("{\"Supplements\":" + supplements + "}")!;
            var expected = supplements.Contains("Price") ? 1 : 0;
            Assert(room.Supplements.Sum(group => group.Count) == expected, "Booking supplement format lost entries");
            if (expected == 1) Assert(room.Supplements.Single().Single().Currency == "AED", "Supplement currency lost");
        }
        foreach (var mode in new[] { "success", "expired", "changed-policy", "rejected", "credentials", "malformed" })
        {
            using var handler = new DetailHandler(mode);
            using var http = new HttpClient(handler);
            var options = Options.Create(new ApiConfig { UserName = "agency", Password = "password",
                EndUserIp = "127.0.0.1", AuthenticateUrl = "https://example.invalid/auth",
                HotelBookingDetailUrl = "https://example.invalid/detail" });
            var tokens = new TokenManager(new ApiClient(http), options);
            var service = new HotelBookingDetailService(http, options, tokens, new FareAudit());
            var input = new GetBookingDetailRequest { EndUserIp = "127.0.0.1", BookingId = 2203250, TokenId = "untrusted-browser-token" };
            try
            {
                var result = await service.GetBookingDetailAsync(input);
                Assert(mode is "success" or "expired" or "changed-policy", "Supplier error was returned as success");
                Assert(result.BookingId == 2203250 && result.TraceId == "trace" && result.BookingReferenceNo == "reference", "Result wrapper/alias mapping failed");
                Assert(result.Rooms.Count == 2 && result.Rooms[0].HotelPassenger[0].PassportExpDate == null && result.HotelName == "Test Hotel", "Room array or itinerary mapping failed");
                Assert(input.TokenId == "untrusted-browser-token", "Request was mutated");
                Assert(result.TotalFare == 120 && result.Currency == "INR" && result.Rooms[0].VerifiedRoomName == "Verified room", "Verified published fare and room metadata were lost on refresh");
                if (mode == "changed-policy")
                    Assert(result.Rooms.All(r => r.CancelPolicies == null || r.CancelPolicies.Count == 0) && string.IsNullOrWhiteSpace(result.LastCancellationDeadline), "Changed supplier policy was overwritten by stale PreBook terms");
                else
                {
                    Assert(result.Rooms[0].CancelPolicies?.Single().ChargeType == "Percentage" && result.Rooms[0].CancelPolicies[0].CancellationCharge == 100, "Saved PreBook cancellation policy was not restored when BookingDetail omitted it");
                    Assert(result.Rooms[1].CancelPolicies?.Single().Index == "2", "Multi-room cancellation policy index was not preserved");
                    Assert(result.LastCancellationDeadline == "2027-04-11 23:59:59" && result.LastVoucherDate == "2027-04-10 23:59:59", "Verified hold deadlines were not restored to BookingDetail");
                }
            }
            catch (HotelSupplierException) when (mode is "rejected" or "credentials" or "malformed") { }
            Assert(handler.AuthCalls == (mode is "expired" or "rejected" ? 2 : 1), "Unexpected authentication count");
            Assert(handler.DetailCalls == (mode is "expired" or "rejected" ? 2 : 1), "Retry must be bounded to one invalid-session refresh");
        }
        Console.WriteLine("Booking detail checks passed: backend token, session refresh, bounded retry, supplier errors, wrapper and multi-room mapping.");
    }

    private static void Assert(bool condition, string message) { if (!condition) throw new Exception(message); }

    private sealed class FareAudit : IHotelBookingAuditRepository
    {
        private static string Terms(string index) => Newtonsoft.Json.JsonConvert.SerializeObject(new
        {
            CancelPolicies = new[] { new TboCancelPolicy { Index = index, FromDate = "2027-04-10 00:00:00", ChargeType = "Percentage", CancellationCharge = 100 } },
            LastCancellationDate = "2027-04-11 23:59:59",
            LastCancellationDeadline = "2027-04-11 23:59:59",
            LastVoucherDate = "2027-04-10 23:59:59"
        });
        public Task<HotelBookedFare?> GetBookedFareAsync(int id, CancellationToken ct) => Task.FromResult<HotelBookedFare?>(new(120m, 10m, "INR", new[] { new HotelBookedRoom(1,"Verified room","Breakfast",Terms("1")), new HotelBookedRoom(2,"Second room","Room only",Terms("2")) }));
        public Task ReconcileAsync(GetBookingDetailResponse detail, CancellationToken ct) => Task.CompletedTask;
        public Task<long> CreateAttemptAsync(HotelBookRequest r,string hash,decimal amount,string currency,IEnumerable<PreBookRoom> rooms,CancellationToken ct,long? hotelCode=null,DateTime? checkIn=null,DateTime? checkOut=null) => throw new NotSupportedException();
        public Task CompleteAsync(long id,HotelBookResponse r,CancellationToken ct) => throw new NotSupportedException();
        public Task MarkNotSubmittedAsync(long id,CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> ReserveCancellationAsync(int id,CancellationToken ct) => throw new NotSupportedException();
        public Task RecordCancellationAsync(int id,int changeId,CancellationToken ct) => throw new NotSupportedException();
        public Task<bool> ReserveVoucherAsync(int id,CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class DetailHandler(string mode) : HttpMessageHandler
    {
        public int AuthCalls, DetailCalls;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var payload = JObject.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            string body;
            if (request.RequestUri!.AbsolutePath == "/auth")
            {
                AuthCalls++;
                Assert((string?)payload["UserName"] == "agency", "Wrong authentication credentials");
                body = Newtonsoft.Json.JsonConvert.SerializeObject(new { TokenId = $"token-{AuthCalls}", Member = new { AgencyId = 1, MemberId = 1 } });
            }
            else
            {
                DetailCalls++;
                Assert((string?)payload["TokenId"] == $"token-{AuthCalls}", "Backend token missing or stale");
                Assert((int?)payload["BookingId"] == 2203250 && (string?)payload["EndUserIp"] == "127.0.0.1", "Lookup payload lost");
                body = mode switch
                {
                    "malformed" => "{}",
                    "credentials" => """{"GetBookingDetailResult":{"ResponseStatus":5,"Error":{"ErrorCode":6}}}""",
                    "rejected" => """{"GetBookingDetailResult":{"ResponseStatus":4,"Error":{"ErrorCode":6}}}""",
                    "expired" when DetailCalls == 1 => """{"GetBookingDetailResult":{"ResponseStatus":4,"Error":{"ErrorCode":6}}}""",
                    "changed-policy" => """{"GetBookingDetailResult":{"ResponseStatus":1,"Error":{"ErrorCode":0},"Status":1,"BookingId":2203250,"TraceId":"trace","BookingRefNo":"reference","HotelName":"Test Hotel","IsCancellationPolicyChanged":true,"Rooms":[{"HotelPassenger":[{"PaxType":1,"PassportExpDate":null}]},{"HotelPassenger":[]}]}}""",
                    _ => """{"GetBookingDetailResult":{"ResponseStatus":1,"Error":{"ErrorCode":0},"Status":1,"BookingId":2203250,"TraceId":"trace","BookingRefNo":"reference","HotelName":"Test Hotel","Rooms":[{"HotelPassenger":[{"PaxType":1,"PassportExpDate":null}]},{"HotelPassenger":[]}]}}"""
                };
            }
            return new(HttpStatusCode.OK) { Content = new StringContent(body) };
        }
    }
}
