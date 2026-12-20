using System.ComponentModel.DataAnnotations;
using WebApi.Models.HotelAPi;
using WebApi.Services;

static class ValidationChecks
{
    public static void Run()
    {
        try
        {
            System.Text.Json.JsonSerializer.Deserialize<HotelPassenger>("{\"GuardianPAN\":\"unsupported\"}");
            throw new Exception("Unsupported guardian fields were silently ignored");
        }
        catch (System.Text.Json.JsonException) { }
        var credentials = new ApiConfig { CredentialMode = "Test", UserName = "live-user", Password = "live-password", TestUsername = "test-user", TestPassword = "test-password" };
        credentials.ApplyCredentialMode();
        if (credentials.UserName != "live-user" || credentials.Password != "live-password" || credentials.StaticCredentials.UserName != "test-user") throw new Exception("Static credentials overwrote agency credentials");
        var staticOnly = new ApiConfig { CredentialMode = "Test", TestUsername = "static-user", TestPassword = "static-password" };
        staticOnly.ApplyCredentialMode();
        if (staticOnly.UserName.Length != 0 || staticOnly.Password.Length != 0) throw new Exception("Static credentials used as agency fallback");
        try
        {
            new ApiConfig { UserName = "TBOStaticAPITest" }.ApplyCredentialMode();
            throw new Exception("Static account accepted for booking");
        }
        catch (InvalidOperationException) { }
        Console.WriteLine("Hotel agency/static credential separation checks passed.");
        HotelBookRequest Create() => new() { HotelRoomsDetails = new() { new() { HotelPassenger = new() {
            new() { FirstName = "Test", LastName = "Guest", PAN = "ABCDE1234F", PaxType = PaxType.Adult }
        } } } };
        void Reject(Action<HotelBookRequest> edit, PreBookValidationInfo rules)
        {
            var request = Create(); request.IsVoucherBooking = true; edit(request);
            try { HotelBookingValidator.Validate(request, rules); }
            catch (ValidationException) { return; }
            throw new Exception("Expected supplier validation rejection");
        }
        Reject(r => r.GetPassengers().First().PAN = null, new() { PanMandatory = true });
        Reject(r => r.GetPassengers().First().PAN = "bad", new() { PanMandatory = true });
        Reject(r => { }, new() { PanCountRequired = 2 });
        Reject(r => r.IsCorporate = true, new() { CorporateBookingAllowed = false });
        Reject(r => r.GetPassengers().First().GSTNumber = "gst", new() { GSTAllowed = true });
        Reject(r => r.HotelRoomsDetails[0].HotelPassenger.Add(new() { FirstName = " test ", LastName = "guest" }), new() { SamePaxNameAllowed = false });
        Reject(r => r.HotelRoomsDetails[0].HotelPassenger.Add(new() { FirstName = "Test", MiddleName = "Other", LastName = "Guest" }), new() { SamePaxNameAllowed = false });
        Reject(r => r.GetPassengers().First().FirstName = "Test Name", new() { SpaceAllowed = false });
        Reject(r => r.GetPassengers().First().LastName = "Guest!", new() { SpecialCharAllowed = false });
        Reject(r => { }, new() { CharLimit = true, PaxNameMinLength = 5 });
        Reject(r => { }, new() { CharLimit = true, PaxNameMaxLength = 3 });
        Reject(r => { }, new() { PackageFare = true });
        Reject(r => r.IsPackageFare = true, new() { PackageDetailsMandatory = true });
        Reject(r => { }, new() { DepartureDetailsMandatory = true });
        Reject(r => r.DepartureTransport = new() { DepartureTransportType = 2, TransportInfoId = "test", Time = DateTime.UtcNow }, new());
        Reject(r => { }, new() { PassportMandatory = true });
        var heldWithoutPan = Create(); heldWithoutPan.IsVoucherBooking = false; heldWithoutPan.GetPassengers().First().PAN = null;
        HotelBookingValidator.Validate(heldWithoutPan, new() { PanMandatory = true, PanCountRequired = 2 });
        var immediateWithoutPan = Create(); immediateWithoutPan.IsVoucherBooking = true; immediateWithoutPan.GetPassengers().First().PAN = null;
        try { HotelBookingValidator.Validate(immediateWithoutPan, new() { PanMandatory = true }); throw new Exception("Immediate voucher booking accepted a missing mandatory PAN"); }
        catch (ValidationException) { }
        var valid = Create();
        valid.IsCorporate = true;
        valid.GetPassengers().First().GSTNumber = "test-gst";
        valid.IsPackageFare = valid.IsPackageDetailsMandatory = true;
        valid.ArrivalTransport = new() { ArrivalTransportType = 0, TransportInfoId = "AB777", Time = DateTime.UtcNow.AddDays(2) };
        valid.DepartureTransport = new() { DepartureTransportType = 1, TransportInfoId = "Car transfer", Time = DateTime.UtcNow.AddDays(3) };
        HotelBookingValidator.Validate(valid, new() { PanMandatory = true, PanCountRequired = 1, CorporateBookingAllowed = true, GSTAllowed = true, PackageFare = true, PackageDetailsMandatory = true, DepartureDetailsMandatory = true, CharLimit = true, PaxNameMinLength = 4, PaxNameMaxLength = 5 });
        try
        {
            HotelBookingValidator.Validate(Create(), new() { PanMandatory=true }, new[] { " abcde1234f " });
            throw new Exception("Configured agency/TBO PAN was accepted");
        }
        catch (ValidationException) { }
        var optionalPan = Create(); optionalPan.GetPassengers().First().PAN = null;
        HotelBookingValidator.Validate(optionalPan, new() { PanMandatory = false, PanCountRequired = 0 });
        optionalPan.GetPassengers().First().PAN = "not-required";
        HotelBookingValidator.Validate(optionalPan, new());
        if (optionalPan.GetPassengers().First().PAN != null) throw new Exception("Optional PAN was forwarded");
        var disabledCorporate = new HotelBookingService(new HttpClient(), Microsoft.Extensions.Options.Options.Create(new ApiConfig()), null!, null!, null!, Microsoft.Extensions.Logging.Abstractions.NullLogger<HotelBookingService>.Instance);
        try { disabledCorporate.BookHotelAsync(new HotelBookRequest { IsCorporate = true }).GetAwaiter().GetResult(); throw new Exception("Corporate launch flag was bypassed"); }
        catch (ValidationException ex) when (ex.Message.Contains("not enabled")) { }
        var permittedNames = Create(); permittedNames.GetPassengers().First().FirstName = "Test Name";
        HotelBookingValidator.Validate(permittedNames, new() { SpaceAllowed = true, SpecialCharAllowed = true, CharLimit = false, PaxNameMaxLength = 1 });
        var alias = Newtonsoft.Json.JsonConvert.DeserializeObject<PreBookValidationInfo>("{\"CorporateBokingAllowed\":true}");
        if (alias?.CorporateBookingAllowed != true) throw new Exception("TBO corporate spelling was lost");
        foreach (var (nationality, country, expected) in new[] { ("US", "IN", true), ("IN", "AE", true), ("US", "AE", false), ("US", "", false) })
            if (WebApi.Models.HotelSearch.HotelSearchValidation.IsNationalityAllowed(nationality, country) != expected)
                throw new Exception("Destination nationality rule failed");
        Console.WriteLine("Hotel PreBook-driven validation checks passed (rejections, optional flags, corporate spelling, configured prohibited PAN and destination nationality).");
    }
}
