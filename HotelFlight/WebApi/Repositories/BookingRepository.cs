using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using WebApi.Models;
using WebApi.Models.FlightAPI;

namespace WebApi.DAL.FlightAPI
{
    public class BookingRepository : IBookingRepository
    {
        private readonly string _connectionString;
        private readonly WebApi.Services.FlightRuntime _runtime;
        public BookingRepository(IConfiguration configuration, WebApi.Services.FlightRuntime? runtime = null)
        {
            _runtime = runtime ?? new();
            _connectionString = configuration.GetConnectionString("ConnStr")
                ?? throw new InvalidOperationException("Connection string 'ConnStr' is not configured.");
        }
        private void AddScope(SqlCommand command)
        {
            command.Parameters.AddWithValue("@Profile", _runtime.ProfileId);
            command.Parameters.AddWithValue("@Environment", _runtime.Environment);
            command.Parameters.AddWithValue("@Owner", _runtime.Owner);
        }

        private async Task<bool> BookingExistsAsync(SqlConnection connection, SqlTransaction transaction, Models.TboBookingDetail booking, CancellationToken ct)
        {
            using var command = new SqlCommand("SELECT TOP(1) Id FROM FlightBookings WITH(UPDLOCK,HOLDLOCK) WHERE PNR=@pnr AND BookingId=@booking AND SupplierProfileId=@Profile AND OwnerId=@Owner", connection, transaction);
            command.Parameters.AddWithValue("@pnr", (object?)booking.PNR ?? DBNull.Value);
            command.Parameters.AddWithValue("@booking", booking.BookingId);
            AddScope(command);
            return await command.ExecuteScalarAsync(ct) != null;
        }
        public async Task SaveBookingAsync(
            Models.TboRootObject root,
            string rawJson,
            CancellationToken cancellationToken = default)
        {
            // 1. Safety Check
            if (root?.Response == null)
                throw new ArgumentNullException("API Response is null or invalid.");
            // 2. Data Extract
            var bookingData = root.Response.Response;
            if (bookingData == null)
                throw new Exception("Booking Data (Inner Response) is null. Booking might have failed.");
            var itin = bookingData.FlightItinerary;
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                await con.OpenAsync(cancellationToken);
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        if (await BookingExistsAsync(con, transaction, bookingData, cancellationToken))
                        { await transaction.CommitAsync(cancellationToken); return; }
                        // --- 1️⃣ Main Booking Save ---
                        string queryBooking = @"
                INSERT INTO FlightBookings 
                (PNR, Status, BookingId, Origin, Destination, AirlineCode, TotalAmount, RawJson, SupplierProfileId, SupplierEnvironment, OwnerId)
                VALUES (@PNR, @Status, @BookingId, @Origin, @Destination, @AirlineCode, @TotalAmount, @RawJson, @Profile, @Environment, @Owner);
                SELECT CAST(SCOPE_IDENTITY() as int);";

                        int newBookingId;
                        using (SqlCommand cmd = new SqlCommand(queryBooking, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@PNR", (object?)bookingData.PNR ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Status", bookingData.Status);
                            cmd.Parameters.AddWithValue("@BookingId", bookingData.BookingId);
                            cmd.Parameters.AddWithValue("@Origin", (object?)itin?.Origin ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Destination", (object?)itin?.Destination ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@AirlineCode", (object?)itin?.AirlineCode ?? DBNull.Value);
                            decimal totalAmount = itin?.Fare?.PublishedFare ?? 0;
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                            cmd.Parameters.AddWithValue("@RawJson", (object?)rawJson ?? DBNull.Value);
                            AddScope(cmd);
                            var result = await cmd.ExecuteScalarAsync(cancellationToken);
                            newBookingId = Convert.ToInt32(result);
                        }

                        // --- 2️⃣ Passengers Save ---
                        if (itin?.Passenger != null)
                        {
                            string queryPax = @"
                    INSERT INTO FlightPassengers 
                    (BookingRefID, FirstName, LastName, TicketNumber, ContactNo, Email, PassportNo, PassportExpiry, GSTNumber) 
                    VALUES (@RefId, @First, @Last, @Ticket, @Contact, @Email, @Passport, @PassportExp, @GST)";

                            foreach (var pax in itin.Passenger)
                            {
                                using (SqlCommand cmd = new SqlCommand(queryPax, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@RefId", newBookingId);
                                    cmd.Parameters.AddWithValue("@First", (object?)pax.FirstName ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Last", (object?)pax.LastName ?? DBNull.Value);
                                    // 🟢 Ticket Ek Hi Baar Add Karo
                                    cmd.Parameters.AddWithValue("@Ticket", (object?)(pax.TicketNumber ?? pax.Ticket?.TicketNumber) ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Contact", (object?)pax.ContactNo ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Email", (object?)pax.Email ?? DBNull.Value);
                                    // 🛑 DUSRI BAAR WALA DELETE KAR DIYA (Yahan error tha)
                                    cmd.Parameters.AddWithValue("@Passport", (object?)pax.PassportNo ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@PassportExp", (object?)pax.PassportExpiry ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@GST", (object?)pax.GSTNumber ?? DBNull.Value);

                                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                                }
                            }
                        }

                        // --- 3️⃣ Segments Save ---
                        if (itin?.Segments != null)
                        {
                            string querySegment = @"
                    INSERT INTO FlightSegments
                    (BookingRefID, AirlineCode, FlightNumber, FareClass, OriginAirport, DestinationAirport, DepTime, ArrTime, CabinClass)
                    VALUES (@RefId, @Airline, @FlightNo, @FareClass, @OriginAirport, @DestAirport, @DepTime, @ArrTime, @CabinClass)";

                            foreach (var seg in itin.Segments)
                            {
                                using (SqlCommand cmd = new SqlCommand(querySegment, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@RefId", newBookingId);
                                    cmd.Parameters.AddWithValue("@Airline", (object?)seg.Airline?.AirlineCode ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@FlightNo", (object?)seg.Airline?.FlightNumber ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@FareClass", (object?)seg.Airline?.FareClass ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@OriginAirport", (object?)seg.Origin?.Airport?.AirportCode ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@DestAirport", (object?)seg.Destination?.Airport?.AirportCode ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@DepTime", (object?)seg.Origin?.DepTime ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@ArrTime", (object?)seg.Destination?.ArrTime ?? DBNull.Value);

                                    // 🟢 CabinClass Null Check Fix (Crash se bachne ke liye)
                                    object? cabinVal = seg.CabinClass == null ? DBNull.Value : seg.CabinClass.ToString();
                                    cmd.Parameters.AddWithValue("@CabinClass", cabinVal);

                                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                                }
                            }
                        }

                        await transaction.CommitAsync(cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        Console.WriteLine("SQL Error: " + ex.Message);
                        throw; // Original error throw karo taaki Controller ko pata chale
                    }
                }
            }
        }

        public async Task<string?> FindDuplicateBookingAsync(
            FlightDuplicateBookingCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            if (criteria == null || criteria.Segments.Count == 0 || criteria.Passengers.Count == 0)
                return null;

            try
            {
                using var con = new SqlConnection(_connectionString);
                await con.OpenAsync(cancellationToken);

                var firstSegment = criteria.Segments[0];
                const string candidateSql = @"
                    SELECT DISTINCT b.Id, b.PNR
                    FROM FlightBookings b
                    INNER JOIN FlightSegments s ON s.BookingRefID = b.Id
                    WHERE b.CreatedDate >= DATEADD(DAY, -5, GETDATE()) AND b.SupplierProfileId=@Profile AND b.OwnerId=@Owner
                      AND s.AirlineCode = @AirlineCode
                      AND s.FlightNumber = @FlightNumber
                      AND s.OriginAirport = @OriginAirport
                      AND s.DestinationAirport = @DestinationAirport
                      AND s.DepTime >= @DepartureDate
                      AND s.DepTime < DATEADD(DAY, 1, @DepartureDate)
                      AND (SELECT COUNT(*) FROM FlightSegments fs WHERE fs.BookingRefID = b.Id) = @SegmentCount
                      AND (SELECT COUNT(*) FROM FlightPassengers fp WHERE fp.BookingRefID = b.Id) = @PassengerCount";

                using var candidateCommand = new SqlCommand(candidateSql, con);
                AddScope(candidateCommand);
                candidateCommand.Parameters.AddWithValue("@AirlineCode", (object?)firstSegment.AirlineCode ?? DBNull.Value);
                candidateCommand.Parameters.AddWithValue("@FlightNumber", (object?)firstSegment.FlightNumber ?? DBNull.Value);
                candidateCommand.Parameters.AddWithValue("@OriginAirport", (object?)firstSegment.OriginAirport ?? DBNull.Value);
                candidateCommand.Parameters.AddWithValue("@DestinationAirport", (object?)firstSegment.DestinationAirport ?? DBNull.Value);
                candidateCommand.Parameters.AddWithValue("@DepartureDate", firstSegment.DepartureTime?.Date ?? (object)DBNull.Value);
                candidateCommand.Parameters.AddWithValue("@SegmentCount", criteria.Segments.Count);
                candidateCommand.Parameters.AddWithValue("@PassengerCount", criteria.Passengers.Count);

                using var candidates = await candidateCommand.ExecuteReaderAsync(cancellationToken);
                var candidateBookings = new List<(int Id, string Pnr)>();
                while (await candidates.ReadAsync(cancellationToken))
                {
                    candidateBookings.Add((
                        Convert.ToInt32(candidates["Id"]),
                        candidates["PNR"] == DBNull.Value ? string.Empty : candidates["PNR"]?.ToString() ?? string.Empty));
                }
                candidates.Close();

                foreach (var candidate in candidateBookings)
                {
                    if (await MatchesDuplicateSegmentsAsync(con, candidate.Id, criteria.Segments, cancellationToken) &&
                        await MatchesDuplicatePassengersAsync(con, candidate.Id, criteria.Passengers, cancellationToken))
                    {
                        return candidate.Pnr;
                    }
                }
            }
            catch (Exception ex)
            {
                // A database outage must not cause a second supplier booking
                // attempt to be made silently. Log and let the normal booking
                // flow decide how to surface the DB health issue.
                Console.WriteLine("Duplicate booking check failed: " + ex.Message);
                throw new WebApi.Services.FlightWorkflowException(503, "Duplicate booking verification is unavailable. Supplier booking was not attempted.");
            }

            return null;
        }

        private static async Task<bool> MatchesDuplicateSegmentsAsync(
            SqlConnection connection,
            int bookingId,
            List<FlightDuplicateSegment> expected,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT AirlineCode, FlightNumber, OriginAirport, DestinationAirport, DepTime
                FROM FlightSegments
                WHERE BookingRefID = @BookingId
                ORDER BY Id";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@BookingId", bookingId);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var actual = new List<FlightDuplicateSegment>();
            while (await reader.ReadAsync(cancellationToken))
            {
                actual.Add(new FlightDuplicateSegment
                {
                    AirlineCode = reader["AirlineCode"]?.ToString(),
                    FlightNumber = reader["FlightNumber"]?.ToString(),
                    OriginAirport = reader["OriginAirport"]?.ToString(),
                    DestinationAirport = reader["DestinationAirport"]?.ToString(),
                    DepartureTime = reader["DepTime"] == DBNull.Value ? null : Convert.ToDateTime(reader["DepTime"])
                });
            }

            return actual.Count == expected.Count && actual.Zip(expected).All(pair =>
                string.Equals(pair.First.AirlineCode, pair.Second.AirlineCode, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(pair.First.FlightNumber, pair.Second.FlightNumber, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(pair.First.OriginAirport, pair.Second.OriginAirport, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(pair.First.DestinationAirport, pair.Second.DestinationAirport, StringComparison.OrdinalIgnoreCase) &&
                pair.First.DepartureTime?.Date == pair.Second.DepartureTime?.Date);
        }

        private static async Task<bool> MatchesDuplicatePassengersAsync(
            SqlConnection connection,
            int bookingId,
            List<FlightDuplicatePassenger> expected,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT FirstName, LastName
                FROM FlightPassengers
                WHERE BookingRefID = @BookingId
                ORDER BY Id";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@BookingId", bookingId);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var actual = new List<FlightDuplicatePassenger>();
            while (await reader.ReadAsync(cancellationToken))
            {
                actual.Add(new FlightDuplicatePassenger
                {
                    FirstName = reader["FirstName"]?.ToString(),
                    LastName = reader["LastName"]?.ToString()
                });
            }

            return actual.Count == expected.Count && actual.Zip(expected).All(pair =>
                string.Equals(pair.First.FirstName?.Trim(), pair.Second.FirstName?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(pair.First.LastName?.Trim(), pair.Second.LastName?.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        public async Task UpdateBookingWithTicketAsync(
            WebApi.Models.TboBookingDetail ticketData,
            string ticketRawJson,
            CancellationToken cancellationToken = default)
        {
            // 1. Safety Check
            // Note: Tumhare naye model me Invoice list 'FlightItinerary' ke andar bhi hai aur bahar bhi.
            // Hum safe side dono check kar lenge.
            if (ticketData == null || ticketData.FlightItinerary == null) return;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                await con.OpenAsync(cancellationToken);

                // 2. Booking ID Nikalo DB se (PNR aur API BookingId match karke)
                string getQuery = "SELECT Id FROM FlightBookings WHERE PNR = @PNR AND BookingId = @ApiId AND SupplierProfileId=@Profile AND OwnerId=@Owner";
                int dbId = 0;

                using (SqlCommand cmd = new SqlCommand(getQuery, con))
                {
                    AddScope(cmd);
                    object pnrParam = (object?)ticketData.PNR ?? DBNull.Value;
                    cmd.Parameters.AddWithValue("@PNR", pnrParam);
                    cmd.Parameters.AddWithValue("@ApiId", ticketData.BookingId);

                    object? res = await cmd.ExecuteScalarAsync(cancellationToken);
                    if (res != null && res != DBNull.Value) dbId = Convert.ToInt32(res);
                }

                if (dbId == 0)
                {
                    throw new InvalidOperationException("Owned booking projection is missing; reconciliation must restore it before ticket update.");
                }

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // --- 3. Invoice Data Nikalo ---
                        // Priority 1: FlightItinerary ke andar Invoice list
                        var invoice = ticketData.FlightItinerary.Invoice?.FirstOrDefault();

                        // Priority 2: Agar andar nahi mila, to bahar wala Invoice list check karo
                        if (invoice == null && ticketData.Invoice != null)
                        {
                            invoice = ticketData.Invoice.FirstOrDefault();
                        }

                        // --- 4. Update FlightBookings ---
                        string updateBookingQuery = @"
                    UPDATE FlightBookings 
                    SET 
                        InvoiceNo = @InvNo,
                        InvoiceAmount = @InvAmt,
                        InvoiceCreatedOn = @InvDate,
                        TicketStatus = @TktStatus,
                        TicketRawJson = @RawJson,
                        Status = CASE WHEN @TktStatus=1 THEN 2 ELSE @BookingStatus END
                    WHERE Id = @RefId";

                        using (SqlCommand cmd = new SqlCommand(updateBookingQuery, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@RefId", dbId);

                            // Invoice Fields (Null handling ke saath)
                            cmd.Parameters.AddWithValue("@InvNo", (object?)invoice?.InvoiceNo ?? DBNull.Value);

                            object invAmt = invoice != null ? invoice.InvoiceAmount : DBNull.Value;
                            cmd.Parameters.AddWithValue("@InvAmt", invAmt);

                            object invDate = (invoice != null && invoice.InvoiceCreatedOn != DateTime.MinValue)
                                             ? invoice.InvoiceCreatedOn
                                             : DBNull.Value;
                            cmd.Parameters.AddWithValue("@InvDate", invDate);

                            // Ticket Status
                            cmd.Parameters.AddWithValue("@TktStatus", ticketData.TicketStatus);
                            cmd.Parameters.AddWithValue("@BookingStatus", ticketData.Status);
                            cmd.Parameters.AddWithValue("@RawJson", (object?)ticketRawJson ?? DBNull.Value);

                            await cmd.ExecuteNonQueryAsync(cancellationToken);
                        }

                        // --- 5. Update Passengers (Tickets) ---
                        string updatePaxQuery = @"
                    UPDATE FlightPassengers 
                    SET 
                        TicketNumber = @TktNo,
                        TicketId = @TktId,
                        IssueDate = @IssueDate,
                        ValidatingAirline = @ValAir,
                        TicketStatus = @PaxStatus
                    WHERE BookingRefID = @RefId AND FirstName = @First AND LastName = @Last";

                        if (ticketData.FlightItinerary.Passenger != null)
                        {
                            foreach (var pax in ticketData.FlightItinerary.Passenger)
                            {
                                var tkt = pax.Ticket;
                                if (tkt != null)
                                {
                                    using (SqlCommand cmd = new SqlCommand(updatePaxQuery, con, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@RefId", dbId);
                                        cmd.Parameters.AddWithValue("@First", pax.FirstName);
                                        cmd.Parameters.AddWithValue("@Last", pax.LastName);

                                        cmd.Parameters.AddWithValue("@TktNo", (object?)tkt.TicketNumber ?? DBNull.Value);
                                        cmd.Parameters.AddWithValue("@TktId", tkt.TicketId);

                                        object tDate = (tkt.IssueDate.HasValue && tkt.IssueDate.Value != DateTime.MinValue)
                                                       ? tkt.IssueDate.Value
                                                       : DBNull.Value;
                                        cmd.Parameters.AddWithValue("@IssueDate", tDate);

                                        cmd.Parameters.AddWithValue("@ValAir", (object?)tkt.ValidatingAirline ?? DBNull.Value);
                                        cmd.Parameters.AddWithValue("@PaxStatus", (object?)tkt.Status ?? DBNull.Value);

                                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                                    }
                                }
                            }
                        }

                        await transaction.CommitAsync(cancellationToken);
                        Console.WriteLine("✅ Database Updated Successfully with Invoice.");
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                        Console.WriteLine("❌ SQL Update Error: " + ex.Message);
                        throw;
                    }
                }
            }
        }


        public async Task<List<FlightTicketViewModel>> SearchTicketsAsync(
            FlightSearchRequestdatabase request,
            CancellationToken cancellationToken = default)
        {
            List<FlightTicketViewModel> ticketList = new List<FlightTicketViewModel>();

            if (!string.IsNullOrWhiteSpace(request.BookingRef) &&
                !long.TryParse(request.BookingRef, out _))
            {
                return ticketList;
            }

            // SQL Query: Jo teeno tables se data utha rahi hai
            string query = @"
                SELECT 
                    b.Id, b.PNR, b.BookingId AS RefNo, b.TotalAmount, b.CreatedDate, b.Status,
                    
                    -- Subquery for Passenger Name
                    (SELECT TOP 1 p.FirstName + ' ' + p.LastName FROM FlightPassengers p WHERE p.BookingRefID = b.Id) AS MainPassenger,
                    
                    -- Subquery for Passenger Count
                    (SELECT COUNT(*) FROM FlightPassengers p WHERE p.BookingRefID = b.Id) AS PaxCount,

                    -- Subquery for Origin
                    (SELECT TOP 1 s.OriginAirport FROM FlightSegments s WHERE s.BookingRefID = b.Id ORDER BY s.Id ASC) AS Origin,

                    -- Subquery for Destination
                    (SELECT TOP 1 s.DestinationAirport FROM FlightSegments s WHERE s.BookingRefID = b.Id ORDER BY s.Id DESC) AS Destination,

                    -- Subquery for Airline
                    (SELECT TOP 1 s.AirlineCode FROM FlightSegments s WHERE s.BookingRefID = b.Id) AS AirlineCode

                FROM FlightBookings b
                WHERE b.SupplierProfileId=@Profile AND b.OwnerId=@Owner";

            // Dynamic Filters append karna
            if (!string.IsNullOrEmpty(request.PnrNo)) query += " AND b.PNR = @Pnr";
            if (!string.IsNullOrEmpty(request.BookingRef) && long.TryParse(request.BookingRef, out _))
                query += " AND b.BookingId = @BookingRefId";
            if (request.FromDate.HasValue && request.ToDate.HasValue) query += " AND b.CreatedDate BETWEEN @FromDate AND @ToDate";

            // Sorting
            query += " ORDER BY b.CreatedDate DESC";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    AddScope(cmd);
                    // Parameters Add karna (Security ke liye)
                    if (!string.IsNullOrEmpty(request.PnrNo)) cmd.Parameters.AddWithValue("@Pnr", request.PnrNo);
                    if (!string.IsNullOrEmpty(request.BookingRef) && long.TryParse(request.BookingRef, out var bookingRefId))
                        cmd.Parameters.AddWithValue("@BookingRefId", bookingRefId);
                    if (request.FromDate.HasValue && request.ToDate.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@FromDate", request.FromDate);
                        cmd.Parameters.AddWithValue("@ToDate", request.ToDate.Value.AddDays(1)); // Include end date
                    }

                    await conn.OpenAsync(cancellationToken);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var item = new FlightTicketViewModel();

                            // Safe reading with DBNull checks
                            item.BookingId = reader["Id"] != DBNull.Value ? Convert.ToInt64(reader["Id"]) : 0;
                            item.PNR = reader["PNR"]?.ToString();
                            item.BookingRefNo = reader["RefNo"]?.ToString();
                            item.TotalAmount = reader["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(reader["TotalAmount"]) : 0;
                            item.BookingDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]).ToString("dd/MM/yyyy") : "";

                            item.PassengerName = reader["MainPassenger"] != DBNull.Value ? reader["MainPassenger"].ToString() : "Unknown";

                            string? origin = reader["Origin"]?.ToString();
                            string? dest = reader["Destination"]?.ToString();
                            item.Route = (!string.IsNullOrEmpty(origin)) ? $"{origin}-{dest}" : "N/A";

                            item.AirlineCode = reader["AirlineCode"]?.ToString();
                            item.PaxCount = reader["PaxCount"] != DBNull.Value ? Convert.ToInt32(reader["PaxCount"]) : 0;

                            // Status Logic (Assuming 1 is Booked)
                            int status = reader["Status"] != DBNull.Value ? Convert.ToInt32(reader["Status"]) : 0;
                            item.TicketStatus = (status == 1) ? "Ticketed" : "Cancelled";

                            ticketList.Add(item);
                        }
                    }
                }
            }

            return ticketList;
        }


        public async Task<InvoiceDatacls?> GetInvoiceDataByPnrAsync(
            string pnr,
            CancellationToken cancellationToken = default)
        {
            InvoiceDatacls invoice = new InvoiceDatacls();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync(cancellationToken);

                // 1. Fetch Booking Details
                string bookingQuery = @"SELECT * FROM FlightBookings WHERE PNR = @PNR AND SupplierProfileId=@Profile AND OwnerId=@Owner";
                int bookingRefId = 0;

                using (SqlCommand cmd = new SqlCommand(bookingQuery, conn))
                {
                    AddScope(cmd);
                    cmd.Parameters.AddWithValue("@PNR", pnr);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            // Map Booking Data
                            invoice.PNR = reader["PNR"]?.ToString() ?? string.Empty;
                            invoice.InvoiceNo = reader["InvoiceNo"]?.ToString() ?? "INV-DRAFT";
                            invoice.InvoiceDate = reader["InvoiceCreatedOn"] != DBNull.Value
                                ? Convert.ToDateTime(reader["InvoiceCreatedOn"]).ToString("dd-MMM-yyyy")
                                : DateTime.Now.ToString("dd-MMM-yyyy");

                            if (reader["BookingId"] != DBNull.Value)
                                bookingRefId = Convert.ToInt32(reader["BookingId"]);

                            decimal totalAmt = reader["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(reader["TotalAmount"]) : 0;

                            invoice.FareDetails = new FareDetailscls
                            {
                                Gross = totalAmt,
                                NetAmount = totalAmt,
                                NetReceivable = totalAmt,
                                AmountInWords = "Rupees " + totalAmt.ToString() + " Only"
                            };
                        }
                        else
                        {
                            return null; // PNR not found
                        }
                    }
                }

                // 2. Fetch Passengers
                string paxQuery = @"SELECT * FROM FlightPassengers WHERE BookingRefID = @BookingId";
                using (SqlCommand cmd = new SqlCommand(paxQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingId", bookingRefId);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        int sNo = 1;
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var pax = new PassengerDetails
                            {
                                SNo = sNo++,
                                PaxName = $"{reader["FirstName"]} {reader["LastName"]}",
                                TicketNo = reader["TicketNumber"]?.ToString() ?? string.Empty,
                                Type = "Adult",
                                Fare = 0,
                                MealCh = 0,
                                SeatCh = 0
                            };
                            invoice.Passengers.Add(pax);

                            if (reader["GSTNumber"] != DBNull.Value)
                            {
                                invoice.PassengerGstDetails.Add(new PassengerGstDetail
                                {
                                    LeadPaxName = pax.PaxName,
                                    GstNumber = reader["GSTNumber"]?.ToString() ?? string.Empty,
                                    Email = reader["Email"]?.ToString() ?? string.Empty,
                                    ContactNumber = reader["ContactNo"]?.ToString() ?? string.Empty
                                });
                            }
                        }
                    }
                }

                // 3. Fetch Segments
                string segQuery = @"SELECT * FROM FlightSegments WHERE BookingRefID = @BookingId";
                using (SqlCommand cmd = new SqlCommand(segQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingId", bookingRefId);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            string sector = $"{reader["OriginAirport"]}-{reader["DestinationAirport"]}";
                            string flight = $"{reader["AirlineCode"]} {reader["FlightNumber"]}";
                            string depDate = reader["DepTime"] != DBNull.Value ? Convert.ToDateTime(reader["DepTime"]).ToString("dd MMM HH:mm") : "";

                            foreach (var p in invoice.Passengers)
                            {
                                if (string.IsNullOrEmpty(p.Sector))
                                {
                                    p.Sector = sector;
                                    p.Flight = flight;
                                    p.DepDate = depDate;
                                    p.Class = reader["FareClass"]?.ToString() ?? string.Empty;
                                }
                            }
                        }
                    }
                }
            } // Connection closes here automatically

            // 4. Hardcode/Fill Static Company Data (BilledBy)
            invoice.BilledBy = new BilledByDetails
            {
                CompanyName = "TBO Tek Limited",
                Address = "Plot No. 78, Sector 44, Gurugram, Haryana, 122003",
                Email = "support@tbo.com",
                Phone = "+91 124 4000000",
                Website = "www.tbo.com",
                State = "Haryana",
                GSTIN = "06AAACT1234F1Z5",
                PAN = "AAACT1234F"
            };

            // 5. Billed To (Client info) - THIS WAS THE FIX
            if (invoice.Passengers.Count > 0)
            {
                invoice.BilledTo = new BilledToDetails
                {
                    CompanyName = "Individual", // Added default company name
                    OwnerName = invoice.Passengers[0].PaxName,
                    Phone = "Refer Passenger",
                    Address = "", // Ensure not null
                    State = "",
                    PAN = "",
                    Email = ""
                };
            }
            else
            {
                // Else part added to prevent NullReferenceException
                invoice.BilledTo = new BilledToDetails
                {
                    CompanyName = "-",
                    OwnerName = "Guest",
                    Address = "-",
                    Phone = "-",
                    State = "-",
                    PAN = "-",
                    Email = "-"
                };
            }

            return invoice;
        }


        // IBookingRepository aur FlightBookingRepository mein add karein

        public async Task UpdateBookingStatusAsync(
            int bookingId,
            int newStatus,
            CancellationToken cancellationToken = default)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                await con.OpenAsync(cancellationToken);
                string query = "UPDATE FlightBookings SET Status = @Status WHERE BookingId = @BookingId AND SupplierProfileId=@Profile AND OwnerId=@Owner";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    AddScope(cmd);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }
            }
        }

        public async Task SaveRoundTripBookingAsync(
            Models.TboRootObject root,
            string rawJson,
            CancellationToken cancellationToken = default)
        {
            // 1. Safety Check
            if (root?.Response == null)
                throw new ArgumentNullException("RoundTrip API Response is null or invalid.");

            // 2. Data Extract
            var bookingData = root.Response.Response;

            if (bookingData == null)
                throw new Exception("RoundTrip Booking Data is null. Booking might have failed.");

            var itin = bookingData.FlightItinerary;

            // 3. Independent Database Transaction
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                await con.OpenAsync(cancellationToken);
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        if (await BookingExistsAsync(con, transaction, bookingData, cancellationToken))
                        { await transaction.CommitAsync(cancellationToken); return; }
                        // --- 1️⃣ Main Booking Save (Round Trip Specific) ---
                        string queryBooking = @"
                    INSERT INTO FlightBookings 
                    (PNR, Status, BookingId, Origin, Destination, AirlineCode, TotalAmount, RawJson, SupplierProfileId, SupplierEnvironment, OwnerId)
                    VALUES (@PNR, @Status, @BookingId, @Origin, @Destination, @AirlineCode, @TotalAmount, @RawJson, @Profile, @Environment, @Owner);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                        int newBookingId;
                        using (SqlCommand cmd = new SqlCommand(queryBooking, con, transaction))
                        {
                            cmd.Parameters.AddWithValue("@PNR", (object?)bookingData.PNR ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Status", bookingData.Status);
                            cmd.Parameters.AddWithValue("@BookingId", bookingData.BookingId);

                            cmd.Parameters.AddWithValue("@Origin", (object?)itin?.Origin ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Destination", (object?)itin?.Destination ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@AirlineCode", (object?)itin?.AirlineCode ?? DBNull.Value);

                            decimal totalAmount = itin?.Fare?.PublishedFare ?? 0;
                            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                            cmd.Parameters.AddWithValue("@RawJson", (object?)rawJson ?? DBNull.Value);
                            AddScope(cmd);

                            // Execute and get the new Primary Key (ID)
                            var result = await cmd.ExecuteScalarAsync(cancellationToken);
                            newBookingId = Convert.ToInt32(result);
                        }

                        // --- 2️⃣ Passengers Save ---
                        if (itin?.Passenger != null)
                        {
                            string queryPax = @"
                        INSERT INTO FlightPassengers 
                        (BookingRefID, FirstName, LastName, TicketNumber, ContactNo, Email, PassportNo, PassportExpiry, GSTNumber) 
                        VALUES (@RefId, @First, @Last, @Ticket, @Contact, @Email, @Passport, @PassportExp, @GST)";

                            foreach (var pax in itin.Passenger)
                            {
                                using (SqlCommand cmd = new SqlCommand(queryPax, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@RefId", newBookingId);
                                    cmd.Parameters.AddWithValue("@First", (object?)pax.FirstName ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Last", (object?)pax.LastName ?? DBNull.Value);

                                    // Ticket Number Check
                                    cmd.Parameters.AddWithValue("@Ticket", (object?)(pax.TicketNumber ?? pax.Ticket?.TicketNumber) ?? DBNull.Value);

                                    cmd.Parameters.AddWithValue("@Contact", (object?)pax.ContactNo ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@Email", (object?)pax.Email ?? DBNull.Value);

                                    cmd.Parameters.AddWithValue("@Passport", (object?)pax.PassportNo ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@PassportExp", (object?)pax.PassportExpiry ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@GST", (object?)pax.GSTNumber ?? DBNull.Value);

                                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                                }
                            }
                        }

                        // --- 3️⃣ Segments Save ---
                        if (itin?.Segments != null)
                        {
                            string querySegment = @"
                        INSERT INTO FlightSegments
                        (BookingRefID, AirlineCode, FlightNumber, FareClass, OriginAirport, DestinationAirport, DepTime, ArrTime, CabinClass)
                        VALUES (@RefId, @Airline, @FlightNo, @FareClass, @OriginAirport, @DestAirport, @DepTime, @ArrTime, @CabinClass)";

                            // Note: Ensure your Model structures Segments correctly (Flat List vs Nested List)
                            // Assuming Flat List as per your working OneWay code
                            foreach (var seg in itin.Segments)
                            {
                                using (SqlCommand cmd = new SqlCommand(querySegment, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@RefId", newBookingId);

                                    cmd.Parameters.AddWithValue("@Airline", (object?)seg.Airline?.AirlineCode ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@FlightNo", (object?)seg.Airline?.FlightNumber ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@FareClass", (object?)seg.Airline?.FareClass ?? DBNull.Value);

                                    cmd.Parameters.AddWithValue("@OriginAirport", (object?)seg.Origin?.Airport?.AirportCode ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@DestAirport", (object?)seg.Destination?.Airport?.AirportCode ?? DBNull.Value);

                                    cmd.Parameters.AddWithValue("@DepTime", (object?)seg.Origin?.DepTime ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("@ArrTime", (object?)seg.Destination?.ArrTime ?? DBNull.Value);

                                    // Cabin Class Null Handling
                                    object? cabinVal = seg.CabinClass == null ? DBNull.Value : seg.CabinClass.ToString();
                                    cmd.Parameters.AddWithValue("@CabinClass", cabinVal);

                                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                                }
                            }
                        }

                        // Sab sahi raha toh Commit karo
                        await transaction.CommitAsync(cancellationToken);
                        Console.WriteLine($"✅ RoundTrip Booking Saved Successfully: {bookingData.BookingId}");
                    }
                    catch (Exception ex)
                    {
                        // Koi bhi gadbad hui toh Rollback (Pura Data Undo)
                        await transaction.RollbackAsync(CancellationToken.None);
                        Console.WriteLine("💥 SQL Error in SaveRoundTripBooking: " + ex.Message);
                        throw; // Error upar Controller ko bhejo
                    }
                }
            }
        }
    }
}
