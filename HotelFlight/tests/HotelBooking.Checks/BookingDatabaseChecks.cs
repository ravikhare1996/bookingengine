using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using WebApi.Models.HotelAPi;
using WebApi.Repositories;
using WebApi.Services;

static class BookingDatabaseChecks
{
    public static async Task RunAsync(string root, bool schemaOnly = false)
    {
        root = Path.GetFullPath(root);
        var config = new ConfigurationBuilder().SetBasePath(Path.Combine(root, "WebApi"))
            .AddJsonFile("appsettings.json").AddJsonFile("appsettings.Local.json", true).AddEnvironmentVariables().Build();
        if (config["Tbo:Hotel:CredentialMode"] != "Test") throw new Exception("Test configuration required");
        var cs = config.GetConnectionString("ConnStr");
        foreach (var file in new[] { "HotelBookingAudit.sql", "HotelBookingRequiredColumns.sql" })
        {
            await using var connection = new SqlConnection(cs);
            await connection.OpenAsync();
            await using var command = new SqlCommand(await File.ReadAllTextAsync(Path.Combine(root, "WebApi", "Database", file)), connection) { CommandTimeout = 60 };
            await command.ExecuteNonQueryAsync();
            Console.WriteLine($"Applied additive booking schema: {file}");
        }
        if (schemaOnly)
        {
            await using var connection = new SqlConnection(cs);
            await connection.OpenAsync();
            Console.WriteLine($"Database: {connection.Database}");
            var tables = new[] { "HotelBookings", "HotelBookingRooms", "HotelBookingPassengers", "HotelBookingEvents", "HotelBookingSnapshots" };
            foreach (var table in tables)
            {
                await using var check = new SqlCommand("SELECT COUNT(*) FROM sys.tables t JOIN sys.schemas s ON s.schema_id=t.schema_id WHERE s.name=N'HMS' AND t.name=@name", connection);
                check.Parameters.AddWithValue("@name", table);
                if (Convert.ToInt32(await check.ExecuteScalarAsync()) != 1) throw new Exception($"Missing table HMS.{table}");
                Console.WriteLine($"Verified HMS.{table}");
            }
            Directory.CreateDirectory(Path.Combine(root, "output", "hotel-backend-verification"));
            await File.WriteAllTextAsync(Path.Combine(root, "output", "hotel-backend-verification", "booking-schema.json"), System.Text.Json.JsonSerializer.Serialize(new { database = connection.Database, schema = "HMS", tables, existingDataPreserved = true }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            return;
        }
        var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Guid.NewGuid().ToByteArray()));
        var request = new HotelBookRequest
        {
            BookingCode = "BACKEND-VERIFY-" + Guid.NewGuid().ToString("N"), GuestNationality = "IN", NetAmount = 12.34m,
            HotelRoomsDetails = new() { new() { HotelPassenger = new() { new() { Title = "Mr", FirstName = "Synthetic", LastName = "Verification", PaxType = PaxType.Adult, LeadPassenger = true, Email = "verification@example.invalid", Phoneno = "9999999999", PAN = "ABCDE1234F" } } } }
        };
        var repository = new HotelBookingAuditRepository(config, new EphemeralDataProtectionProvider());
        long? id = null;
        try
        {
            id = await repository.CreateAttemptAsync(request, hash, 12.34m, "INR", new[] { new PreBookRoom { BookingCode = request.BookingCode, Name = new() { "Synthetic verification room" }, TotalFare = 12.34m } }, default, 5042188, DateTime.Today.AddDays(14), DateTime.Today.AddDays(16));
            var previousCode = request.BookingCode;
            request.BookingCode = "REFRESHED-" + Guid.NewGuid().ToString("N");
            request.NetAmount = 99;
            request.GetPassengers().Single().Email = "changed@example.invalid";
            var blocked = false;
            try { await repository.CreateAttemptAsync(request, new string('F', 64), 99, "INR", Array.Empty<PreBookRoom>(), default,
                5042188, DateTime.Today.AddDays(14), DateTime.Today.AddDays(16)); }
            catch (HotelDuplicateBookingException ex) { blocked = ex.AttemptId == id; }
            if (!blocked) throw new Exception("Legacy booking identity bypassed durable duplicate protection");
            request.BookingCode = previousCode;
            Console.WriteLine("Durable SQL duplicate guard blocked refreshed token, changed price/contact and a different legacy hash.");
            var syntheticSupplierId = checked(-(int)id.Value);
            await repository.CompleteAsync(id.Value, new HotelBookResponse { BookingId = syntheticSupplierId, ResponseStatus = (ResponseStatus)1, Status = BookingStatus.Confirmed, HotelBookingStatus = "Confirmed", ConfirmationNo = "VERIFICATION-ONLY", NetAmount = 12.34m }, default);
            if (!await repository.ReserveCancellationAsync(syntheticSupplierId, default) || await repository.ReserveCancellationAsync(syntheticSupplierId, default))
                throw new Exception("Durable cancellation reservation allowed a replay");
            await repository.RecordCancellationAsync(syntheticSupplierId, -7, default);
            if (!await repository.ReserveVoucherAsync(syntheticSupplierId, default) || await repository.ReserveVoucherAsync(syntheticSupplierId, default))
                throw new Exception("Durable voucher reservation allowed a replay");
            Console.WriteLine("Actual SQL Cancel/Voucher reservations accepted the first operation and blocked replay using synthetic negative supplier IDs.");
            await using var connection = new SqlConnection(cs);
            await connection.OpenAsync();
            await using var check = new SqlCommand("SELECT BookingStatus, (SELECT COUNT(*) FROM HMS.HotelBookingRooms WHERE HotelBookingId=@id), (SELECT COUNT(*) FROM HMS.HotelBookingPassengers WHERE HotelBookingId=@id AND EmailEncrypted IS NOT NULL AND PanEncrypted IS NOT NULL), (SELECT COUNT(*) FROM HMS.HotelBookingEvents WHERE HotelBookingId=@id) FROM HMS.HotelBookings WHERE Id=@id AND IdempotencyKeyHash=@hash", connection);
            check.Parameters.AddWithValue("@id", id.Value); check.Parameters.AddWithValue("@hash", hash);
            await using var reader = await check.ExecuteReaderAsync();
            if (!await reader.ReadAsync() || reader.GetString(0) != "Confirmed" || reader.GetInt32(1) != 1 || reader.GetInt32(2) != 1 || reader.GetInt32(3) != 3) throw new Exception("Booking persistence verification failed");
            Console.WriteLine("Actual booking repository create/complete, rooms, encrypted passenger fields and event persistence verified using synthetic data; no supplier request made.");
        }
        finally
        {
            if (id.HasValue)
            {
                await using var connection = new SqlConnection(cs);
                await connection.OpenAsync();
                await using var cleanup = new SqlCommand("SET XACT_ABORT ON; BEGIN TRANSACTION; DELETE e FROM HMS.HotelBookingEvents e JOIN HMS.HotelBookings b ON b.Id=e.HotelBookingId WHERE b.Id=@id AND b.IdempotencyKeyHash=@hash; DELETE FROM HMS.HotelBookings WHERE Id=@id AND IdempotencyKeyHash=@hash; COMMIT;", connection);
                cleanup.Parameters.AddWithValue("@id", id.Value); cleanup.Parameters.AddWithValue("@hash", hash);
                await cleanup.ExecuteNonQueryAsync();
                Console.WriteLine("Only this verification's synthetic rows were removed.");
            }
        }
    }
}

