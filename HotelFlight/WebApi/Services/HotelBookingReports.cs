using WebApi.Models.HotelAPi;
using WebApi.Models.HotelSearch;
using System.Text.Json;
namespace WebApi.Services;

public sealed class HotelBookingReports(HotelReportDb db)
{
    const string From="""
 FROM HMS.HotelBookings b LEFT JOIN HMS.Hotels h ON h.HotelCode=b.HotelCode
 OUTER APPLY(SELECT TOP(1) CONCAT(p.FirstName,' ',p.LastName) LeadGuestName FROM HMS.HotelBookingPassengers p WHERE p.HotelBookingId=b.Id ORDER BY p.IsLeadPassenger DESC,p.PassengerSequence) lead
""";
    const string Fields="""
b.Id id,b.CreatedAtUtc createdUtc,b.SupplierBookingRefNo bookingRefNo,b.ConfirmationNo confirmationNo,
b.SupplierBookingId bookingId,b.BookingCorrelationId correlationId,b.TraceId traceId,b.HotelCode hotelCode,h.HotelName hotelName,h.City_ID cityId,
lead.LeadGuestName leadGuestName,COALESCE(b.BookedNetAmount,b.VerifiedNetAmount) amount,b.Currency currency,b.BookingStatus status,b.VoucherStatus voucherStatus,
b.CheckIn checkIn,b.CheckOut checkOut
""";
    public async Task<object> Report(HotelBookingReportRequest q,CancellationToken ct)
    {
        var (from,until)=q.UtcRange();
        var where="""
 WHERE (@from IS NULL OR b.CreatedAtUtc>=@from) AND (@until IS NULL OR b.CreatedAtUtc<@until)
 AND (@status IS NULL OR b.BookingStatus=@status) AND (@city IS NULL OR h.City_ID=@city)
 AND (@search IS NULL OR b.SupplierBookingRefNo LIKE '%'+@search+'%' OR b.ConfirmationNo LIKE '%'+@search+'%'
 OR CONVERT(varchar(30),b.SupplierBookingId)=@search OR h.HotelName LIKE '%'+@search+'%' OR lead.LeadGuestName LIKE '%'+@search+'%')
""";
        (string,object?)[] args=[("@from",from),("@until",until),("@status",q.BookingStatus),("@city",q.CityId),("@search",q.Search),("@offset",(q.Page-1)*q.PageSize),("@take",q.PageSize)];
        var count=await db.Query("SELECT COUNT(*) n"+From+where,ct,args);var total=Convert.ToInt32(count[0]["n"]);
        var items=await db.Query("SELECT "+Fields+From+where+" ORDER BY b.CreatedAtUtc DESC,b.Id DESC OFFSET @offset ROWS FETCH NEXT @take ROWS ONLY",ct,args);
        if(items.Count>0)await AddChildren(items,ct);
        var currencies=await db.Query("SELECT b.Currency currency,COUNT(*) bookingCount,SUM(COALESCE(b.BookedNetAmount,b.VerifiedNetAmount)) amount,SUM(CASE WHEN COALESCE(b.BookedNetAmount,b.VerifiedNetAmount) IS NULL THEN 1 ELSE 0 END) unknownAmountCount"+From+where+" GROUP BY b.Currency",ct,args);
        var statuses=await db.Query("SELECT b.BookingStatus status,COUNT(*) bookingCount"+From+where+" GROUP BY b.BookingStatus",ct,args);
        return new {items,totalCount=total,q.Page,q.PageSize,hasMore=(long)q.Page*q.PageSize<total,summary=new {bookingCount=total,byCurrency=currencies,byStatus=statuses},timeZone="UTC"};
    }
    public async Task<object?> Detail(int bookingId,CancellationToken ct)
    {
        var rows=await db.Query("SELECT "+Fields+From+" WHERE b.SupplierBookingId=@id",ct,("@id",bookingId));
        if(rows.Count==0)return null;if(rows.Count>1)throw new InvalidOperationException("Supplier booking ID is not unique; use correlation ID.");
        await AddChildren(rows,ct);
        rows[0]["auditTimeline"]=await db.Query("SELECT EventType eventType,EventStatus status,OccurredAtUtc occurredUtc,HttpStatusCode httpStatusCode,SupplierStatusCode supplierStatusCode,SupplierErrorCode supplierErrorCode FROM HMS.HotelBookingEvents WHERE HotelBookingId=@id ORDER BY OccurredAtUtc,Id",ct,("@id",rows[0]["id"]));
        return rows[0];
    }
    async Task AddChildren(List<Dictionary<string,object?>> bookings,CancellationToken ct)
    {
        var ids=string.Join(',',bookings.Select(x=>x["id"]));
        var rooms=await db.Query("SELECT HotelBookingId parentId,RoomSequence roomSequence,RoomName roomName,MealType mealPlan,IsRefundable isRefundable,TotalFare fare,TotalTax tax,Adults adults,Children children,CancellationPolicyJson cancellationPolicy FROM HMS.HotelBookingRooms WHERE HotelBookingId IN(SELECT TRY_CAST(value AS bigint) FROM STRING_SPLIT(@ids,',')) ORDER BY RoomSequence",ct,("@ids",ids));
        foreach(var r in rooms)
        {
            try{r["cancellationPolicy"]=r["cancellationPolicy"] is string json?JsonSerializer.Deserialize<List<TboCancelPolicy>>(json):null;}catch(JsonException){r["cancellationPolicy"]=null;}
        }
        var passengers=await db.Query("""
SELECT HotelBookingId parentId,PassengerSequence passengerSequence,RoomSequence roomSequence,PaxType paxType,IsLeadPassenger isLeadPassenger,Title title,FirstName firstName,MiddleName middleName,LastName lastName,Age age,
CASE WHEN EmailEncrypted IS NOT NULL THEN '***' END email,CASE WHEN PhoneEncrypted IS NOT NULL THEN '***' END phone
FROM HMS.HotelBookingPassengers WHERE HotelBookingId IN(SELECT TRY_CAST(value AS bigint) FROM STRING_SPLIT(@ids,',')) ORDER BY PassengerSequence
""",ct,("@ids",ids));
        foreach(var b in bookings)
        {
            var childRooms=rooms.Where(r=>Equals(r["parentId"],b["id"])).Select(r=>r.Where(x=>x.Key!="parentId").ToDictionary(x=>x.Key,x=>x.Value)).ToArray();
            b["rooms"]=childRooms;b["passengers"]=passengers.Where(r=>Equals(r["parentId"],b["id"])).Select(r=>r.Where(x=>x.Key!="parentId").ToDictionary(x=>x.Key,x=>x.Value)).ToArray();
            b["isRefundable"]=childRooms.Length==1?childRooms[0]["isRefundable"]:null;
            b["mealPlan"]=childRooms.Length==1?childRooms[0]["mealPlan"]:null;
            b["cancellationPolicy"]=childRooms.Length==1?childRooms[0]["cancellationPolicy"]:null;
            b["occupancy"]=childRooms.Select(r=>new {roomSequence=r["roomSequence"],adults=r["adults"],children=r["children"]}).ToArray();
            b["fare"]=childRooms.Length==1?childRooms[0]["fare"]:null;b["tax"]=childRooms.Length==1?childRooms[0]["tax"]:null;
        }
    }
}

