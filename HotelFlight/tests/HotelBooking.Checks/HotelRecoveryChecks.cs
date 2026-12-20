using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using WebApi.Repositories;
using WebApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi.Controllers.HotelAPi;

static class HotelRecoveryChecks
{
    const string Trace = "11111111-1111-1111-1111-111111111111";
    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    static HotelBookRequest Request() => new() { BookingCode = "123!TB!1!TB!" + Trace + "!TB!AFF!", GuestNationality = "IN",
        NetAmount = 100, EndUserIp = "127.0.0.1", IsVoucherBooking = true,
        HotelRoomsDetails = new() { new() { HotelPassenger = new() { new() { Title = "Mr", FirstName = "Test", LastName = "Guest",
            PaxType = PaxType.Adult, LeadPassenger = true, Email = "test@example.invalid", Phoneno = "9999999999" } } } } };
    static GenerateVoucherRequest VoucherRequest(string mode) => new()
    {
        BookingId = 1234,
        EndUserIp = "127.0.0.1",
        TokenId = "untrusted",
        HotelRoomsDetails = mode == "voucher-no-pan" ? null : new()
        {
            new() { HotelPassenger = new() { new()
            {
                PaxId = mode == "voucher-unknown-pax" ? 999 : 101,
                PAN = mode == "voucher-invalid-pan" ? "not-a-pan" : "ABCDE1234F"
            } } }
        }
    };

    public static async Task RunAsync()
    {
        var stay = new[] { DateTime.UtcNow.Date.AddDays(7), DateTime.UtcNow.Date.AddDays(9) };
        var original = Request(); var identity = HotelBookingIdentity.Key(original, "123", stay);
        Check(HotelPassenger.CanonicalTitle("Miss") == "Ms" && HotelPassenger.CanonicalTitle("mstr", true) == "Mr" &&
            HotelPassenger.CanonicalTitle("mstr") == null, "Reviewed supplier title normalization failed");
        HotelHoldDeadline.Validate(new[] { "2099-01-01T00:00:00Z" }, new[] { "31-12-2098 23:59:59" }, DateTimeOffset.UtcNow);
        HotelHoldDeadline.Validate(Array.Empty<string?>(), new[] { "2027-04-11T23:59:59" }, DateTimeOffset.UtcNow);
        // LastVoucherDate is optional in TBO responses; LastCancellationDate is the
        // required deadline for a hold. Exercise invalid values on that required field.
        foreach (var dates in new[] { new string?[] { null }, new string?[] { "ambiguous" }, new string?[] { "2000-01-01T00:00:00Z" } })
        {
            var rejected = false;
            try { HotelHoldDeadline.Validate(new[] { "2099-01-01T00:00:00Z" }, dates, DateTimeOffset.UtcNow); }
            catch (System.ComponentModel.DataAnnotations.ValidationException) { rejected = true; }
            Check(rejected, "Missing/invalid/expired required LastCancellationDate accepted");
        }
        var changed = Request(); changed.BookingCode = "different-token"; changed.NetAmount = 200;
        var guest = changed.GetPassengers().Single(); guest.Title = "Ms"; guest.Email = "other@example.invalid";
        guest.FirstName = " test "; guest.LastName = "GUEST"; guest.Age = 30;
        Check(identity == HotelBookingIdentity.Key(changed, "123", stay), "Refreshed tokens/price/contact/title/casing bypass duplicate protection");
        Check(identity != HotelBookingIdentity.Key(changed, "456", stay), "Different hotel blocked by identical identity");
        Check(identity != HotelBookingIdentity.Key(changed, "123", new[] { stay[0].AddDays(1), stay[1].AddDays(1) }), "Different dates blocked by identical identity");

        foreach (var mode in new[] { "confirmed", "unresolved", "wrongtrace", "disconnect", "duplicate", "api-pending", "api-duplicate" })
        {
            using var handler = new RecoveryHandler(mode == "api-pending" ? "unresolved" : mode.Replace("api-", ""));
            using var http = new HttpClient(handler);
            var options = Options.Create(new ApiConfig { UserName = "test", Password = "test", AuthenticateUrl = "https://example.invalid/auth",
                HotelPreBookUrl = "https://example.invalid/prebook", HotelBookUrl = "https://example.invalid/book",
                HotelBookingDetailUrl = "https://example.invalid/detail", HotelCancelUrl = "https://example.invalid/cancel" });
            var detail = new HotelBookingDetailService(http, options, new TokenManager(new ApiClient(http), options));
            using var cache = new MemoryCache(new MemoryCacheOptions());
            var input = Request();
            HotelOfferContext.Remember(cache, input.BookingCode, new HotelSearchRequest { GuestNationality = "IN", Rooms = new() { new() { Adults = 1 } } }, DateTime.UtcNow);
            cache.Set("hotel-offer-stay:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input.BookingCode))), stay);
            var audit = new FakeAudit { Duplicate = mode.EndsWith("duplicate") };
            var service = new HotelBookingService(http, options, new HotelPreBookService(http, options), cache, audit,
                NullLogger<HotelBookingService>.Instance, detail);
            if (mode.StartsWith("api-"))
            {
                var controller = new HotelBookingController(service, NullLogger<HotelBookingController>.Instance)
                    { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };
                var result = (ObjectResult)await controller.Book(input, default);
                Check(result.StatusCode == (mode == "api-pending" ? 202 : 409), "Pending/duplicate API status is incorrect");
                Check((bool?)JObject.FromObject(result.Value!)["Retryable"] == false, "API permits mutation retry after uncertainty");
                Check(handler.BookCalls == (mode == "api-pending" ? 1 : 0), "API repeated an unsafe booking");
                continue;
            }
            try
            {
                var result = await service.BookHotelAsync(input);
                Check(mode is "confirmed" or "disconnect" && result.BookingId == 1234 && audit.Completed, "Unverified booking reported confirmed");
            }
            catch (HotelPendingOperationException ex)
            { Check(mode is "unresolved" or "wrongtrace" && ex.AttemptId == 7 && ex.Lookup.TraceId == Trace, "Pending booking lost recovery reference"); }
            catch (HotelDuplicateBookingException)
            { Check(mode == "duplicate" && handler.BookCalls == 0, "Duplicate booking reached supplier"); }
            Check(handler.BookCalls == (mode == "duplicate" ? 0 : 1), "Supplier Book was replayed");
            Check(handler.DetailCalls == (mode == "duplicate" ? 0 : 1), "Book recovery lookup was missing or repeated");
        }

        foreach (var mode in new[] { "cancelled", "unresolved", "alreadyreserved" })
        {
            using var handler = new RecoveryHandler(mode); using var http = new HttpClient(handler);
            var options = Options.Create(new ApiConfig { UserName = "test", Password = "test", AuthenticateUrl = "https://example.invalid/auth",
                HotelBookingDetailUrl = "https://example.invalid/detail", HotelCancelUrl = "https://example.invalid/cancel" });
            var tokens = new TokenManager(new ApiClient(http), options);
            var detail = new HotelBookingDetailService(http, options, tokens);
            var audit = new FakeAudit { CancellationReserved = mode == "alreadyreserved" };
            var service = new HotelCancelService(http, options, detail, tokens, audit);
            var input = new SendChangeRequest { BookingId = 1234, EndUserIp = "127.0.0.1", TokenId = "browser-token", Remarks = "Test" };
            try { var result = await service.CancelHotelAsync(input); Check(mode == "cancelled" && result.ReconciledBooking?.Status == 6, "Cancellation not verified"); }
            catch (HotelPendingOperationException ex) { Check(mode != "cancelled" && ex.Lookup.BookingId == 1234, "Cancellation recovery reference lost"); }
            Check(input.TokenId == "browser-token", "Cancellation changed client request");
            Check(handler.CancelCalls == (mode == "alreadyreserved" ? 0 : 1) && handler.DetailCalls == 1, "Cancellation replayed or lookup missing");
        }
        foreach (var mode in new[] { "voucher-success", "voucher-timeout", "voucher-unresolved", "voucher-expired", "voucher-repeat", "voucher-no-pan", "voucher-unknown-pax", "voucher-invalid-pan", "voucher-prohibited-pan", "voucher-rejected" })
        {
            using var handler = new RecoveryHandler(mode); using var http = new HttpClient(handler);
            var options = Options.Create(new ApiConfig { UserName = "test", Password = "test", AuthenticateUrl = "https://example.invalid/auth",
                HotelBookingDetailUrl = "https://example.invalid/detail", HotelVoucherUrl = "https://example.invalid/voucher",
                DisallowedHotelPans = mode == "voucher-prohibited-pan" ? new[] { "ABCDE1234F" } : Array.Empty<string>() });
            var tokens = new TokenManager(new ApiClient(http), options);
            var detail = new HotelBookingDetailService(http, options, tokens);
            var audit = new FakeAudit { CancellationReserved = mode == "voucher-repeat" };
            var service = new HotelVoucherService(http, options, detail, tokens, audit);
            try
            {
                var result = await service.GenerateVoucherAsync(VoucherRequest(mode));
                Check(mode is "voucher-success" or "voucher-timeout" && result.VoucherStatus, "Unverified voucher returned as successful");
            }
            catch (HotelPendingOperationException) { Check(mode is "voucher-unresolved" or "voucher-repeat", "Voucher unexpectedly pending"); }
            catch (HotelVoucherRejectedException ex) { Check(mode == "voucher-rejected" && !ex.Message.Contains("ABCDE1234F", StringComparison.Ordinal), "Supplier rejection was not reported safely or retry was not classified definitively"); }
            catch (System.ComponentModel.DataAnnotations.ValidationException) { Check(mode is "voucher-expired" or "voucher-no-pan" or "voucher-unknown-pax" or "voucher-invalid-pan" or "voucher-prohibited-pan", "Voucher PAN/deadline validation unexpectedly rejected"); }
            Check(handler.VoucherCalls == (mode is "voucher-expired" or "voucher-repeat" or "voucher-no-pan" or "voucher-unknown-pax" or "voucher-invalid-pan" or "voucher-prohibited-pan" ? 0 : 1), "Voucher replayed or PAN/deadline validation bypassed");
            Check(audit.VoucherRejections == (mode == "voucher-rejected" ? 1 : 0), "Definitive TBO rejection was not released for a corrected retry");
        }
        Console.WriteLine("Hotel stable duplicate identity and Book/Cancel/Voucher timeout, disconnect, wrong-result, deadline and no-replay recovery checks passed.");
    }

    sealed class FakeAudit : IHotelBookingAuditRepository
    {
        public bool Duplicate, Completed, CancellationReserved;
        public int VoucherRejections;
        public Task<long> CreateAttemptAsync(HotelBookRequest request, string hash, decimal amount, string currency, IEnumerable<PreBookRoom> rooms,
            CancellationToken ct, long? hotelCode = null, DateTime? checkIn = null, DateTime? checkOut = null)
        { if (Duplicate) throw new HotelDuplicateBookingException(1, null, Trace); return Task.FromResult(7L); }
        public Task CompleteAsync(long id, HotelBookResponse response, CancellationToken ct) { Completed = true; return Task.CompletedTask; }
        public Task MarkNotSubmittedAsync(long id, CancellationToken ct) => Task.CompletedTask;
        public Task<bool> ReserveCancellationAsync(int id, CancellationToken ct) => Task.FromResult(!CancellationReserved);
        public Task RecordCancellationAsync(int id, int change, CancellationToken ct) => Task.CompletedTask;
        public Task<bool> ReserveVoucherAsync(int id, CancellationToken ct) => Task.FromResult(!CancellationReserved);
        public Task RecordVoucherRejectionAsync(int id, int responseStatus, int? errorCode, CancellationToken ct) { VoucherRejections++; return Task.CompletedTask; }
        public Task ReconcileAsync(GetBookingDetailResponse detail, CancellationToken ct) => Task.CompletedTask;
    }

    sealed class RecoveryHandler(string mode) : HttpMessageHandler
    {
        public int BookCalls, DetailCalls, CancelCalls, VoucherCalls;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = JObject.Parse(await request.Content!.ReadAsStringAsync(ct));
            object payload;
            switch (request.RequestUri!.AbsolutePath)
            {
                case "/auth": payload = new { TokenId = "server-token", Member = new { AgencyId = 1, MemberId = 1 } }; break;
                case "/prebook":
                    Check((string?)body["PaymentMode"] == "Limit", "PreBook payment mode missing");
                    payload = new { Status = new { Code = 200 }, HotelResult = new[] { new { HotelCode = "123", Currency = "INR",
                        Rooms = new[] { new { BookingCode = (string?)body["BookingCode"], Name = new[] { "Room" }, TotalFare = 100, NetAmount = 100 } } } } }; break;
                case "/book":
                    BookCalls++; Check(body["TraceId"] == null, "Recovery-only trace leaked into supplier Book contract");
                    if (mode == "disconnect") throw new OperationCanceledException("Browser disconnected"); throw new HttpRequestException("Supplier response lost");
                case "/cancel": CancelCalls++; Check((string?)body["TokenId"] == "server-token", "Browser token forwarded to supplier"); throw new TaskCanceledException("Timeout");
                case "/voucher":
                    VoucherCalls++; Check((string?)body["TokenId"] == "server-token", "Browser token forwarded to voucher supplier");
                    Check((bool?)body["IsCorporate"] == false, "Voucher did not identify this as an Agent/Buyer personal booking");
                    var voucherPax = body["HotelRoomsDetails"]?[0]?["HotelPassenger"]?[0] as JObject;
                    Check((int?)voucherPax?["PaxId"] == 101 && (string?)voucherPax?["PAN"] == "ABCDE1234F", "Supplier PaxId/PAN mapping missing from GenerateVoucher");
                    Check(voucherPax!.Properties().Select(p => p.Name).OrderBy(n => n).SequenceEqual(new[] { "PAN", "PaxId" }), "Unneeded guest data was sent with the voucher PAN");
                    if (mode == "voucher-timeout" || mode == "voucher-unresolved") throw new HttpRequestException("Voucher response lost");
                    payload = mode == "voucher-rejected"
                        ? new { GenerateVoucherResult = new { ResponseStatus = 3, Status = 1, BookingId = 1234,
                            VoucherStatus = false, HotelBookingStatus = "Confirmed", Error = new { ErrorCode = 36, ErrorMessage = "Invalid PAN ABCDE1234F" } } }
                        : new { GenerateVoucherResult = new { ResponseStatus = 1, Status = 1, BookingId = 1234,
                            VoucherStatus = true, HotelBookingStatus = "Confirmed", Error = new { ErrorCode = 0, ErrorMessage = "" } } }; break;
                case "/detail":
                    DetailCalls++; if (mode == "unresolved" || mode == "alreadyreserved") throw new HttpRequestException("Status unavailable");
                    if (mode == "voucher-unresolved" && DetailCalls > 1) throw new HttpRequestException("Status unavailable");
                    payload = new { GetBookingDetailResult = new { ResponseStatus = 1, Error = new { ErrorCode = 0 },
                        Status = mode == "cancelled" ? 6 : 1, BookingId = 1234, TraceId = mode == "wrongtrace" ? "other-trace" : Trace,
                        VoucherStatus = mode == "voucher-timeout" && DetailCalls > 1,
                        LastVoucherDate = mode == "voucher-expired" ? "2000-01-01T00:00:00Z" : "2099-01-01T00:00:00Z",
                        LastCancellationDate = "2099-01-01T00:00:00Z",
                        HotelBookingStatus = mode == "cancelled" ? "Cancelled" : "Confirmed",
                        Rooms = new[] { new { HotelPassenger = new[] { new { PaxId = 101, PAN = (string?)null, PaxType = 1, LeadPassenger = true } } } } } }; break;
                default: throw new Exception("Unexpected endpoint");
            }
            return new(HttpStatusCode.OK) { Content = new StringContent(JsonConvert.SerializeObject(payload)) };
        }
    }
}
