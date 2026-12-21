using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;

namespace WebApi.Repositories;

public sealed class HotelBookingAuditRepository : IHotelBookingAuditRepository
{
    private readonly string _connectionString;
    private readonly IDataProtector _protector;
    public HotelBookingAuditRepository(IConfiguration configuration, IDataProtectionProvider protectionProvider)
    { _connectionString = configuration.GetConnectionString("ConnStr")!; _protector = protectionProvider.CreateProtector("HMS.HotelBookingPassengers.v1"); }

    public async Task<long> CreateAttemptAsync(HotelBookRequest request, string idempotencyHash, decimal verifiedAmount, string currency, IEnumerable<PreBookRoom> rooms, CancellationToken ct, long? hotelCode = null, DateTime? checkIn = null, DateTime? checkOut = null)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct); await using var tx = await connection.BeginTransactionAsync(ct);
        // Serialize the short reservation transaction across API instances. Check the
        // offer hash as well, so older attempts made with the former hash stay guarded.
        await using (var guard = new SqlCommand(@"
DECLARE @lockResult int;
EXEC @lockResult = sys.sp_getapplock @Resource=N'HMS.HotelBookings.CreateAttempt',
    @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=15000;
IF @lockResult < 0 THROW 51000, 'Hotel booking reservation lock unavailable.', 1;
SELECT TOP(1) b.Id,b.SupplierBookingId,b.TraceId FROM HMS.HotelBookings b WITH(UPDLOCK,HOLDLOCK)
WHERE (b.IdempotencyKeyHash=@identity OR b.BookingCodeHash=@offer OR
 (b.HotelCode=@hotel AND b.CheckIn=@checkIn AND b.CheckOut=@checkOut
  AND (SELECT COUNT(*) FROM HMS.HotelBookingPassengers p WHERE p.HotelBookingId=b.Id)=@count
  AND NOT EXISTS(
   SELECT p.PaxType,UPPER(REPLACE(p.FirstName,' ','')),UPPER(REPLACE(p.LastName,' ','')),COUNT(*)
   FROM HMS.HotelBookingPassengers p WHERE p.HotelBookingId=b.Id
   GROUP BY p.PaxType,UPPER(REPLACE(p.FirstName,' ','')),UPPER(REPLACE(p.LastName,' ',''))
   EXCEPT
   SELECT PaxType,FirstName,LastName,COUNT(*)
   FROM OPENJSON(@guests) WITH(PaxType int,FirstName nvarchar(50),LastName nvarchar(50))
   GROUP BY PaxType,FirstName,LastName)))
AND b.BookingStatus NOT IN(N'Cancelled',N'BookFailed',N'Failed',N'NotSubmitted',N'OfferChanged') ORDER BY b.Id;", connection, (SqlTransaction)tx))
        {
            guard.Parameters.AddWithValue("@identity", idempotencyHash);
            guard.Parameters.AddWithValue("@offer", Hash(request.BookingCode));
            guard.Parameters.AddWithValue("@hotel", (object?)hotelCode ?? DBNull.Value);
            guard.Parameters.AddWithValue("@checkIn", (object?)checkIn ?? DBNull.Value);
            guard.Parameters.AddWithValue("@checkOut", (object?)checkOut ?? DBNull.Value);
            var guests = request.GetPassengers().Select(p => new { PaxType = (int)p.PaxType,
                FirstName = p.FirstName.Replace(" ", "").ToUpperInvariant(), LastName = p.LastName.Replace(" ", "").ToUpperInvariant() }).ToArray();
            guard.Parameters.AddWithValue("@count", guests.Length);
            guard.Parameters.AddWithValue("@guests", Newtonsoft.Json.JsonConvert.SerializeObject(guests));
            await using var previous = await guard.ExecuteReaderAsync(ct);
            if (await previous.ReadAsync(ct))
                throw new WebApi.Services.HotelDuplicateBookingException(previous.GetInt64(0),
                    previous.IsDBNull(1) ? null : previous.GetInt32(1), previous.IsDBNull(2) ? null : previous.GetString(2));
        }
        var correlationId = Guid.NewGuid(); long bookingId;
        await using (var cmd = new SqlCommand(@"INSERT HMS.HotelBookings(BookingCorrelationId,IdempotencyKeyHash,BookingCodeHash,GuestNationality,Currency,RequestedNetAmount,VerifiedNetAmount,BookingStatus)
OUTPUT INSERTED.Id VALUES(@c,@i,@b,@n,@currency,@requested,@verified,N'Pending');", connection, (SqlTransaction)tx))
        {
            cmd.Parameters.AddWithValue("@c", correlationId); cmd.Parameters.AddWithValue("@i", idempotencyHash); cmd.Parameters.AddWithValue("@b", Hash(request.BookingCode));
            cmd.Parameters.AddWithValue("@n", request.GuestNationality.ToUpperInvariant()); cmd.Parameters.AddWithValue("@currency", currency); cmd.Parameters.AddWithValue("@requested", request.NetAmount); cmd.Parameters.AddWithValue("@verified", verifiedAmount);
            bookingId = Convert.ToInt64(await cmd.ExecuteScalarAsync(ct));
        }
        await using (var metadata = new SqlCommand("UPDATE HMS.HotelBookings SET HotelCode=@hotel,TraceId=@trace,CheckIn=@checkIn,CheckOut=@checkOut WHERE Id=@id",connection,(SqlTransaction)tx))
        {
            metadata.Parameters.AddWithValue("@checkIn",(object?)checkIn??DBNull.Value);metadata.Parameters.AddWithValue("@checkOut",(object?)checkOut??DBNull.Value);
            metadata.Parameters.AddWithValue("@hotel",(object?)hotelCode??DBNull.Value);
            metadata.Parameters.AddWithValue("@trace",(object?)request.TraceId??DBNull.Value);
            metadata.Parameters.AddWithValue("@id",bookingId);await metadata.ExecuteNonQueryAsync(ct);
        }
        var offer = rooms.SingleOrDefault();
        if(offer!=null)
        for(var roomIndex=0;roomIndex<request.HotelRoomsDetails.Count;roomIndex++)
        {
            var pax=request.HotelRoomsDetails[roomIndex].HotelPassenger;
            await using var room = new SqlCommand(@"INSERT HMS.HotelBookingRooms(HotelBookingId,RoomSequence,BookingCodeHash,RoomName,MealType,IsRefundable,TotalFare,TotalTax,CancellationPolicyJson,Adults,Children)
VALUES(@b,@s,@hash,@name,@meal,@refundable,@fare,@tax,@policy,@adults,@children)",connection,(SqlTransaction)tx);
            room.Parameters.AddWithValue("@b",bookingId);room.Parameters.AddWithValue("@s",roomIndex+1);room.Parameters.AddWithValue("@hash",Hash(request.BookingCode));
            room.Parameters.AddWithValue("@name",(object?)offer.Name.ElementAtOrDefault(roomIndex)??DBNull.Value);room.Parameters.AddWithValue("@meal",(object?)offer.MealType??DBNull.Value);
            room.Parameters.AddWithValue("@refundable",(object?)offer.IsRefundable??DBNull.Value);
            room.Parameters.AddWithValue("@fare",request.HotelRoomsDetails.Count==1?(object)offer.TotalFare:DBNull.Value);
            room.Parameters.AddWithValue("@tax",request.HotelRoomsDetails.Count==1?(object?)offer.TotalTax??DBNull.Value:DBNull.Value);
            room.Parameters.AddWithValue("@policy",System.Text.Json.JsonSerializer.Serialize(new
            {
                CancelPolicies = offer.CancelPolicies,
                offer.LastCancellationDate,
                offer.LastCancellationDeadline,
                offer.LastVoucherDate
            }));
            room.Parameters.AddWithValue("@adults",pax.Count(x=>(int)x.PaxType==1));room.Parameters.AddWithValue("@children",pax.Count(x=>(int)x.PaxType==2));
            await room.ExecuteNonQueryAsync(ct);
        }
        if (offer != null)
        {
            await using var snapshot = new SqlCommand("INSERT HMS.HotelBookingSnapshots(HotelBookingId,SnapshotType,PayloadMaskedJson) VALUES(@id,N'VerifiedFare',@json)", connection, (SqlTransaction)tx);
            snapshot.Parameters.AddWithValue("@id", bookingId);
            snapshot.Parameters.AddWithValue("@json", System.Text.Json.JsonSerializer.Serialize(new { offer.TotalFare, offer.TotalTax, Currency = currency }));
            await snapshot.ExecuteNonQueryAsync(ct);
        }
        var passengers = request.GetPassengers().ToArray();
        for (var index = 0; index < passengers.Length; index++)
        {
            var p = passengers[index]; await using var cmd = new SqlCommand(@"INSERT HMS.HotelBookingPassengers(HotelBookingId,PassengerSequence,PaxType,IsLeadPassenger,Title,FirstName,MiddleName,LastName,Age,EmailEncrypted,PhoneEncrypted,PassportNoEncrypted,PassportIssueDate,PassportExpiryDate,PanEncrypted,RoomSequence)
VALUES(@b,@s,@pax,@lead,@title,@first,@middle,@last,@age,@email,@phone,@passport,@issue,@expiry,@pan,@room);", connection, (SqlTransaction)tx);
            cmd.Parameters.AddWithValue("@room", request.HotelRoomsDetails.FindIndex(r=>r.HotelPassenger.Contains(p))+1); cmd.Parameters.AddWithValue("@b", bookingId); cmd.Parameters.AddWithValue("@s", index + 1); cmd.Parameters.AddWithValue("@pax", (int)p.PaxType); cmd.Parameters.AddWithValue("@lead", p.LeadPassenger); cmd.Parameters.AddWithValue("@title", p.Title); cmd.Parameters.AddWithValue("@first", p.FirstName); cmd.Parameters.AddWithValue("@middle", (object?)p.MiddleName ?? DBNull.Value); cmd.Parameters.AddWithValue("@last", p.LastName); cmd.Parameters.AddWithValue("@age", (object?)p.Age ?? DBNull.Value);
            // DBNull passed through AddWithValue is inferred as nvarchar, which
            // SQL Server cannot insert into the encrypted varbinary columns.
            cmd.Parameters.Add("@email", System.Data.SqlDbType.VarBinary, -1).Value = Protect(p.Email);
            cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarBinary, -1).Value = Protect(p.Phoneno);
            cmd.Parameters.Add("@passport", System.Data.SqlDbType.VarBinary, -1).Value = Protect(p.PassportNo);
            cmd.Parameters.AddWithValue("@issue", (object?)p.PassportIssueDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@expiry", (object?)p.PassportExpDate ?? DBNull.Value);
            cmd.Parameters.Add("@pan", System.Data.SqlDbType.VarBinary, -1).Value = Protect(p.PAN);
            await cmd.ExecuteNonQueryAsync(ct);
        }
        await EventAsync(connection, (SqlTransaction)tx, bookingId, correlationId, "PreBook", "Succeeded", "Supplier fare verified; booking request ready.", ct);
        await tx.CommitAsync(ct); return bookingId;
    }

    public async Task CompleteAsync(long id, HotelBookResponse response, CancellationToken ct)
    {
        var storageStatus = response.Status == BookingStatus.VerifyPrice && response.BookingId is not > 0 &&
            (response.IsPriceChanged || response.IsCancellationPolicyChanged)
            ? "OfferChanged" : response.HotelBookingStatus ?? response.Status.ToString();
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand(@"UPDATE HMS.HotelBookings SET SupplierBookingId=@supplierId,SupplierBookingRefNo=@ref,ConfirmationNo=@confirmation,BookedNetAmount=@amount,BookingStatus=@status,VoucherStatus=@voucher,IsPriceChanged=@priceChanged,IsCancellationPolicyChanged=@policyChanged,TraceId=COALESCE(@trace,TraceId),UpdatedAtUtc=SYSUTCDATETIME() WHERE Id=@id; INSERT HMS.HotelBookingEvents(HotelBookingId,BookingCorrelationId,EventType,EventStatus,Message) SELECT Id,BookingCorrelationId,'Book',@status,'Supplier booking response received.' FROM HMS.HotelBookings WHERE Id=@id;", connection);
        cmd.Parameters.AddWithValue("@trace",(object?)response.TraceId??DBNull.Value);cmd.Parameters.AddWithValue("@id", id); cmd.Parameters.AddWithValue("@supplierId", (object?)response.BookingId ?? DBNull.Value); cmd.Parameters.AddWithValue("@ref", (object?)response.BookingRefNo ?? DBNull.Value); cmd.Parameters.AddWithValue("@confirmation", (object?)response.ConfirmationNo ?? DBNull.Value); cmd.Parameters.AddWithValue("@amount", (object?)response.NetAmount ?? DBNull.Value); cmd.Parameters.AddWithValue("@status", storageStatus); cmd.Parameters.AddWithValue("@voucher", response.VoucherStatus); cmd.Parameters.AddWithValue("@priceChanged", response.IsPriceChanged); cmd.Parameters.AddWithValue("@policyChanged", response.IsCancellationPolicyChanged); await cmd.ExecuteNonQueryAsync(ct);
    }
    public async Task<HotelBookedFare?> GetBookedFareAsync(int supplierBookingId, CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand(@"
SELECT TOP(1) b.Currency,
 COALESCE(TRY_CONVERT(decimal(28,10),JSON_VALUE(s.PayloadMaskedJson,'$.TotalFare')),r.TotalFare) TotalFare,
 COALESCE(TRY_CONVERT(decimal(28,10),JSON_VALUE(s.PayloadMaskedJson,'$.TotalTax')),r.TotalTax) TotalTax
FROM HMS.HotelBookings b
OUTER APPLY(SELECT TOP(1) PayloadMaskedJson FROM HMS.HotelBookingSnapshots WHERE HotelBookingId=b.Id AND SnapshotType=N'VerifiedFare' ORDER BY Id DESC) s
OUTER APPLY(SELECT SUM(TotalFare) TotalFare,SUM(TotalTax) TotalTax FROM HMS.HotelBookingRooms WHERE HotelBookingId=b.Id HAVING COUNT(*)=COUNT(TotalFare)) r
WHERE b.SupplierBookingId=@id ORDER BY b.Id DESC;
SELECT r.RoomSequence,r.RoomName,r.MealType,r.CancellationPolicyJson FROM HMS.HotelBookingRooms r
WHERE r.HotelBookingId=(SELECT TOP(1) Id FROM HMS.HotelBookings WHERE SupplierBookingId=@id ORDER BY Id DESC) ORDER BY r.RoomSequence",connection);
        cmd.Parameters.AddWithValue("@id",supplierBookingId);
        await using var reader=await cmd.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct)||reader.IsDBNull(0)||reader.IsDBNull(1))return null;
        var fare=Convert.ToDecimal(reader.GetValue(1),System.Globalization.CultureInfo.InvariantCulture);decimal? tax=reader.IsDBNull(2)?null:Convert.ToDecimal(reader.GetValue(2),System.Globalization.CultureInfo.InvariantCulture);var currency=Convert.ToString(reader.GetValue(0),System.Globalization.CultureInfo.InvariantCulture)??"";
        var rooms=new List<HotelBookedRoom>();
        if(await reader.NextResultAsync(ct))while(await reader.ReadAsync(ct))rooms.Add(new HotelBookedRoom(Convert.ToInt32(reader.GetValue(0),System.Globalization.CultureInfo.InvariantCulture),reader.IsDBNull(1)?null:reader.GetString(1),reader.IsDBNull(2)?null:reader.GetString(2),reader.IsDBNull(3)?null:reader.GetString(3)));
        return new HotelBookedFare(fare,tax,currency,rooms);
    }
    public async Task MarkNotSubmittedAsync(long id, CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand("UPDATE HMS.HotelBookings SET BookingStatus=N'NotSubmitted',UpdatedAtUtc=SYSUTCDATETIME() WHERE Id=@id AND BookingStatus=N'Pending'", connection);
        cmd.Parameters.AddWithValue("@id", id); await cmd.ExecuteNonQueryAsync(ct);
    }
    public async Task<bool> ReserveCancellationAsync(int bookingId, CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand(@"
UPDATE HMS.HotelBookings SET CancellationStatus=N'PendingVerification',UpdatedAtUtc=SYSUTCDATETIME()
WHERE SupplierBookingId=@id AND CancellationStatus IS NULL;
SELECT @@ROWCOUNT;", connection);
        cmd.Parameters.AddWithValue("@id", bookingId);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) == 1;
    }
    public async Task RecordCancellationAsync(int bookingId, int changeRequestId, CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand(@"
UPDATE HMS.HotelBookings SET CancellationStatus=N'Submitted',CancellationRequestId=@change,UpdatedAtUtc=SYSUTCDATETIME()
WHERE SupplierBookingId=@id;", connection);
        cmd.Parameters.AddWithValue("@id", bookingId); cmd.Parameters.AddWithValue("@change", changeRequestId);
        await cmd.ExecuteNonQueryAsync(ct);
    }
    public async Task<bool> ReserveVoucherAsync(int bookingId, CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var tx = await connection.BeginTransactionAsync(ct);
        await using var cmd = new SqlCommand(@"
DECLARE @lockResult int;
EXEC @lockResult=sys.sp_getapplock @Resource=N'HMS.HotelBookings.Voucher',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;
IF @lockResult < 0 THROW 51000,'Hotel voucher reservation lock unavailable.',1;
INSERT HMS.HotelBookingEvents(HotelBookingId,BookingCorrelationId,EventType,EventStatus,Message)
SELECT TOP(1) b.Id,b.BookingCorrelationId,N'Voucher',N'PendingVerification',N'Voucher reserved; retrieve booking details before any retry.'
FROM HMS.HotelBookings b WHERE b.SupplierBookingId=@id
AND NOT EXISTS(SELECT 1 FROM HMS.HotelBookingEvents e WHERE e.HotelBookingId=b.Id AND e.EventType=N'Voucher' AND e.EventStatus<>N'Rejected')
ORDER BY b.Id;
SELECT @@ROWCOUNT;", connection, (SqlTransaction)tx);
        cmd.Parameters.AddWithValue("@id", bookingId);
        var reserved = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) == 1;
        await tx.CommitAsync(ct); return reserved;
    }
    public async Task RecordVoucherRejectionAsync(int bookingId, int responseStatus, int? errorCode, CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand(@"
UPDATE HMS.HotelBookingEvents SET EventStatus=N'Rejected',
Message=CONCAT(N'TBO definitively rejected GenerateVoucher. ResponseStatus=',@status,N'; ErrorCode=',COALESCE(CONVERT(nvarchar(20),@error),N'not supplied'),N'. BookingDetail confirmed the booking remains on hold.')
WHERE Id=(SELECT TOP(1) e.Id FROM HMS.HotelBookingEvents e
JOIN HMS.HotelBookings b ON b.Id=e.HotelBookingId
WHERE b.SupplierBookingId=@id AND e.EventType=N'Voucher' AND e.EventStatus=N'PendingVerification'
ORDER BY e.Id DESC);", connection);
        cmd.Parameters.AddWithValue("@id", bookingId); cmd.Parameters.AddWithValue("@status", responseStatus);
        cmd.Parameters.AddWithValue("@error", (object?)errorCode ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }
    public async Task ReconcileAsync(GetBookingDetailResponse detail, CancellationToken ct)
    {
        if (detail.BookingId <= 0 || detail.Status is not (0 or 1 or 6) || detail.IsPriceChanged || detail.IsCancellationPolicyChanged ||
            string.Equals(detail.HotelBookingStatus, "Pending", StringComparison.OrdinalIgnoreCase)) return;
        if (detail.Status == 0 && !string.Equals(detail.HotelBookingStatus, "BookFailed", StringComparison.OrdinalIgnoreCase)) return;
        await using var connection = new SqlConnection(_connectionString); await connection.OpenAsync(ct);
        await using var cmd = new SqlCommand(@"
UPDATE HMS.HotelBookings SET SupplierBookingId=@id,SupplierBookingRefNo=COALESCE(@ref,SupplierBookingRefNo),
ConfirmationNo=COALESCE(@confirmation,ConfirmationNo),BookingStatus=@status,VoucherStatus=@voucher,
CancellationStatus=CASE WHEN @status=N'Cancelled' THEN N'Cancelled' ELSE CancellationStatus END,
UpdatedAtUtc=SYSUTCDATETIME()
WHERE SupplierBookingId=@id OR (SupplierBookingId IS NULL AND TraceId=@trace);", connection);
        cmd.Parameters.AddWithValue("@id", detail.BookingId); cmd.Parameters.AddWithValue("@ref", (object?)detail.BookingRefNo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@confirmation", (object?)detail.ConfirmationNo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@status", detail.Status switch { 6 => "Cancelled", 0 => "BookFailed", _ => "Confirmed" });
        cmd.Parameters.AddWithValue("@voucher", detail.VoucherStatus); cmd.Parameters.AddWithValue("@trace", (object?)detail.TraceId ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }
    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value ?? "")));
    private object Protect(string? value) => string.IsNullOrWhiteSpace(value) ? DBNull.Value : Encoding.UTF8.GetBytes(_protector.Protect(value));
    private static async Task EventAsync(SqlConnection c, SqlTransaction t, long id, Guid correlation, string type, string status, string message, CancellationToken ct) { await using var cmd = new SqlCommand("INSERT HMS.HotelBookingEvents(HotelBookingId,BookingCorrelationId,EventType,EventStatus,Message) VALUES(@id,@c,@t,@s,@m)", c, t); cmd.Parameters.AddWithValue("@id",id);cmd.Parameters.AddWithValue("@c",correlation);cmd.Parameters.AddWithValue("@t",type);cmd.Parameters.AddWithValue("@s",status);cmd.Parameters.AddWithValue("@m",message);await cmd.ExecuteNonQueryAsync(ct); }
}


