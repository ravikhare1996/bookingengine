using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Data;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models.HotelAPi;
using WebApi.Models.HotelDetail;

namespace WebApi.Services
{
    public partial class HotelDetailSyncService
    {
        private readonly ApiClient _client;
        private readonly SqlConnection _connection;
        private readonly string _connectionString;
        private readonly ApiConfig _config;
        public HotelDetailSyncService(
            ApiClient client,
            IOptions<ApiConfig> config,
            IConfiguration configuration)
        {
            _client = client;
            _config = config.Value;
            _connectionString = configuration.GetConnectionString("ConnStr")!;
            _connection = new SqlConnection(_connectionString);
        }
        private async Task<List<HotelItem>> GetPendingHotels()
        {
            var hotels = new List<HotelItem>();

            //using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                SELECT 
    HotelCode,
    HotelName,
    City_ID,
    CountryCode,
    Address,
    HotelRating,
    Latitude,
    Longitude,
    CountryName,
    FaxNumber,
    Description
FROM HMS.Hotels h
WHERE ISNULL(h.Detail_Updated, 0) = 0
   OR NOT EXISTS (
       SELECT 1
       FROM HMS.HotelImages i
       WHERE i.HotelCode = h.HotelCode
         AND NULLIF(LTRIM(RTRIM(i.ImageUrl)), '') IS NOT NULL
   );", _connection);

            await _connection.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                hotels.Add(new HotelItem
                {
                    HotelCode = reader.GetInt64(reader.GetOrdinal("HotelCode")),
                    HotelName = reader.IsDBNull("HotelName") ? null : reader.GetString("HotelName"),
                    City_ID = reader.GetInt32(reader.GetOrdinal("City_ID")),

                    CountryCode = reader.IsDBNull("CountryCode")
                        ? null
                        : reader.GetString("CountryCode"),

                    Address = reader.IsDBNull("Address")
                        ? null
                        : reader.GetString("Address"),

                    HotelRating = reader.IsDBNull("HotelRating")
                        ? HotelRating.OneStar
                        : (HotelRating)reader.GetInt32(reader.GetOrdinal("HotelRating")),

                    Latitude = reader.IsDBNull("Latitude")
                        ? null
                        : reader.GetString("Latitude"),

                    Longitude = reader.IsDBNull("Longitude")
                        ? null
                        : reader.GetString("Longitude"),

                    CountryName = reader.IsDBNull("CountryName")
                        ? null
                        : reader.GetString("CountryName"),

                    FaxNumber = reader.IsDBNull("FaxNumber")
                        ? null
                        : reader.GetString("FaxNumber"),

                    Description = reader.IsDBNull("Description")
                        ? null
                        : reader.GetString("Description")
                });
            }
            await _connection.CloseAsync();
            return hotels;
        }

        public async Task SyncAllHotelDetailAsync()
        {
           var objHotels= await GetPendingHotels();
            foreach (var hotel in objHotels)
            {
                await SyncHotelAsync(hotel.HotelCode);
            }
        }

        public async Task<HotelDetailSyncBatchResult> SyncHotelDetailsForCityAsync(int cityId, int take, CancellationToken cancellationToken = default)
        {
            if (cityId <= 0) throw new ArgumentOutOfRangeException(nameof(cityId));
            take = Math.Clamp(take, 1, 100);
            var hotelCodes = new List<long>();
            await using (var connection = new SqlConnection(_connectionString))
            await using (var command = new SqlCommand(@"
SELECT TOP (@Take) HotelCode
FROM HMS.Hotels h
WHERE h.City_ID = @CityId
  AND (
      ISNULL(h.Detail_Updated, 0) = 0
      OR NOT EXISTS (
          SELECT 1
          FROM HMS.HotelImages i
          WHERE i.HotelCode = h.HotelCode
            AND NULLIF(LTRIM(RTRIM(i.ImageUrl)), '') IS NOT NULL
      )
  )
ORDER BY HotelCode;", connection))
            {
                command.Parameters.AddWithValue("@Take", take);
                command.Parameters.AddWithValue("@CityId", cityId);
                await connection.OpenAsync(cancellationToken);
                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken)) hotelCodes.Add(reader.GetInt64(0));
            }

            var result = new HotelDetailSyncBatchResult { CityId = cityId, Selected = hotelCodes.Count };
            foreach (var hotelCode in hotelCodes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try { await SyncHotelAsync(hotelCode); result.Succeeded++; }
                catch (Exception ex) { result.Failed++; result.Failures.Add(new HotelDetailSyncFailure(hotelCode, HotelReportDb.FailureMessage(HotelReportDb.SafeFailure(ex)))); }
            }
            return result;
        }
        private async Task<string> SyncHotelCoreAsync(long hotelCode, bool imagesOnly)
        {
            //var apiResponse = await _client.GetHotelDetailsAsync(
            //    tokenId,
            //    "127.0.0.1",
            //    hotelCode);

            //if (apiResponse?.Status?.Code != 200)
            //    return;
            var apiResponse = await GetHotelDetailsAsync(hotelCode);
            if (apiResponse?.HotelDetails == null || apiResponse.HotelDetails.Count != 1 || apiResponse.HotelDetails[0].HotelCode.ToString() != hotelCode.ToString())
                throw new InvalidOperationException("Supplier returned no hotel details.");
           
            if (!imagesOnly && apiResponse.HotelDetails[0].Description == null) throw new InvalidOperationException("Supplier omitted hotel details.");
            if (imagesOnly && apiResponse.HotelDetails[0].Images == null) throw new InvalidOperationException("Supplier omitted images.");
            await _connection.OpenAsync();
            using var tx = _connection.BeginTransaction();

            try
            {
                if (!imagesOnly) { await UpsertDescription(apiResponse, tx);
                await ReplaceFacilities(apiResponse, tx); }
                await ReplaceImages(apiResponse, tx);
                if (!imagesOnly) { await ReplaceAttractions(apiResponse, tx);
                await ReplaceRoomsStatic(apiResponse, tx);
                await UpdateHotelDetailStatus(apiResponse, tx); }
                var images = apiResponse.HotelDetails[0].Images;
                var imageStatus = images == null ? "unknown" : images.Any(x => !string.IsNullOrWhiteSpace(x)) ? "available" : "noImages";
                using var state = new SqlCommand(@"UPDATE HMS.HotelSyncState SET
DetailStatus=CASE WHEN @imagesOnly=1 THEN DetailStatus ELSE 'complete' END,
ImageStatus=@imageStatus,LastSuccessUtc=CASE WHEN @imagesOnly=1 THEN LastSuccessUtc ELSE SYSUTCDATETIME() END,
LastImageSuccessUtc=SYSUTCDATETIME(),ConsecutiveFailures=0,LastErrorCode=NULL,LastErrorMessage=NULL,NextRetryUtc=NULL WHERE HotelCode=@code", _connection,tx);
                state.Parameters.AddWithValue("@imagesOnly",imagesOnly); state.Parameters.AddWithValue("@imageStatus",imageStatus); state.Parameters.AddWithValue("@code",hotelCode);
                await state.ExecuteNonQueryAsync();
                tx.Commit();
                return imageStatus;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
            finally { await _connection.CloseAsync(); }
        }
        private async Task<TboHotelDetailsResponse> GetHotelDetailsAsync(long hotelCode)
        {
            var byteArray = Encoding.ASCII.GetBytes($"{_config.StaticCredentials.UserName}:{_config.StaticCredentials.Password}");
            var payload = new
            {
                HotelCodes = hotelCode.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Language = "EN",
                IsRoomDetailRequired = true
            };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, _config.HotelDetailsUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
            request.Content = content;

            var response = await _client.SendAsync(request);
            var respString = await response.Content.ReadAsStringAsync();

            //Console.WriteLine("HotelDetails Raw Response: " + respString);

            response.EnsureSuccessStatusCode();
            var settings = new JsonSerializerSettings
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            };
            var result = JsonConvert.DeserializeObject<TboHotelDetailsResponse>(
       respString, settings);

            if (result?.Status?.Code != 200)
            {
                throw new Exception(
                    $"TBO HotelDetails failed: {result?.Status?.Description}");
            }

            // Safety check (array is expected)
            if (result.HotelDetails == null)
            {
                result.HotelDetails = new List<TboHotelDetail>();
            }
            return result;
        }
        private async Task UpsertDescription(TboHotelDetailsResponse data,SqlTransaction tx)
        {
            var cmd = new SqlCommand(@"
MERGE HMS.HotelDescription AS T
USING (SELECT @HotelCode AS HotelCode, @Lang AS Lang) S
ON T.HotelCode = S.HotelCode AND T.Language = S.Lang
WHEN MATCHED THEN
  UPDATE SET Description = @Desc, HotelPolicy = @Policy,
             LastUpdatedOn = SYSUTCDATETIME()
WHEN NOT MATCHED THEN
  INSERT (HotelCode, Language, Description, HotelPolicy)
  VALUES (@HotelCode, @Lang, @Desc, @Policy);",
                _connection, tx);

            cmd.Parameters.AddWithValue("@HotelCode", data.HotelDetails.FirstOrDefault()?.HotelCode);
            cmd.Parameters.AddWithValue("@Lang", "EN");
            cmd.Parameters.AddWithValue("@Desc", data.HotelDetails.FirstOrDefault()?.Description ?? "");
            cmd.Parameters.AddWithValue("@Policy", data.HotelDetails.FirstOrDefault()?.HotelPolicy ?? "");

            await cmd.ExecuteNonQueryAsync();
        }
        private async Task ReplaceFacilities(TboHotelDetailsResponse data,SqlTransaction tx)
        {
            if (data.HotelDetails[0].HotelFacilities == null) return;
            await new SqlCommand(
                "DELETE FROM HMS.HotelFacilities WHERE HotelCode=@HotelCode",
                _connection, tx)
            {
                Parameters = { new("@HotelCode", data.HotelDetails.FirstOrDefault()?.HotelCode) }
            }.ExecuteNonQueryAsync();

            if (data.HotelDetails.FirstOrDefault()?.HotelFacilities == null) return;

            foreach (var f in data.HotelDetails.FirstOrDefault()?.HotelFacilities)
            {
                var cmd = new SqlCommand(
                    "INSERT INTO HMS.HotelFacilities (HotelCode, FacilityName) VALUES (@H,@F)",
                    _connection, tx);

                cmd.Parameters.AddWithValue("@H", data.HotelDetails.FirstOrDefault()?.HotelCode);
                cmd.Parameters.AddWithValue("@F", f);

                await cmd.ExecuteNonQueryAsync();
            }
        }
        private async Task ReplaceImages(TboHotelDetailsResponse data,SqlTransaction tx)
        {
            var hotel = data.HotelDetails?.FirstOrDefault();
            if (hotel == null)
                return;

            if (hotel.Images == null || !hotel.Images.Any(x => !string.IsNullOrWhiteSpace(x))) return;
            // Preserve existing images when the supplier omits or returns no usable images.
            using (var deleteCmd = new SqlCommand(
                "DELETE FROM HMS.HotelImages WHERE HotelCode = @HotelCode",
                _connection, tx))
            {
                deleteCmd.Parameters.AddWithValue("@HotelCode", hotel.HotelCode);
                await deleteCmd.ExecuteNonQueryAsync();
            }

            // 2️⃣ No images returned
            if (hotel.Images == null || hotel.Images.Count == 0)
                return;

            // 3️⃣ Insert new images
            int order = 1;

            foreach (var imageUrl in hotel.Images)
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                    continue;

                using var insertCmd = new SqlCommand(@"
INSERT INTO HMS.HotelImages
(HotelCode, ImageUrl, SortOrder)
VALUES (@H, @U, @O)", _connection, tx);

                insertCmd.Parameters.AddWithValue("@H", hotel.HotelCode);
                insertCmd.Parameters.AddWithValue("@U", imageUrl.Trim());
                insertCmd.Parameters.AddWithValue("@O", order++);

                await insertCmd.ExecuteNonQueryAsync();
            }
        }

        private async Task ReplaceAttractions(TboHotelDetailsResponse data,SqlTransaction tx)
        {
            var hotel = data.HotelDetails?.FirstOrDefault();
            if (hotel == null)
                return;

            if (hotel.Attractions == null) return;
            // 1️⃣ Delete existing attractions
            using (var deleteCmd = new SqlCommand(
                "DELETE FROM HMS.HotelAttractions WHERE HotelCode = @HotelCode",
                _connection, tx))
            {
                deleteCmd.Parameters.AddWithValue("@HotelCode", hotel.HotelCode);
                await deleteCmd.ExecuteNonQueryAsync();
            }

            // 2️⃣ No attractions returned
            if (hotel.Attractions == null || hotel.Attractions.Count == 0)
                return;

            // 3️⃣ Insert new attractions
            foreach (var attraction in hotel.Attractions.Values)
            {
                if (string.IsNullOrWhiteSpace(attraction))
                    continue;

                using var insertCmd = new SqlCommand(@"
INSERT INTO HMS.HotelAttractions
(HotelCode, AttractionName)
VALUES (@H, @N)", _connection, tx);

                insertCmd.Parameters.AddWithValue("@H", hotel.HotelCode);
                insertCmd.Parameters.AddWithValue("@N", attraction.Trim());

                await insertCmd.ExecuteNonQueryAsync();
            }
        }

        private async Task ReplaceRoomsStatic(TboHotelDetailsResponse data,SqlTransaction tx)
        {
            var hotel = data.HotelDetails?.FirstOrDefault();
            if (hotel == null)
                return;

            if (hotel.RoomDetails == null) return;
            // 1️⃣ Delete old rooms and room images
            using (var cmd = new SqlCommand(
                "DELETE FROM HMS.HotelRoomImages WHERE HotelCode = @H;" +
                "DELETE FROM HMS.HotelRoomsStatic WHERE HotelCode = @H;",
                _connection, tx))
            {
                cmd.Parameters.AddWithValue("@H", hotel.HotelCode);
                await cmd.ExecuteNonQueryAsync();
            }

            if (hotel.RoomDetails == null || hotel.RoomDetails.Count == 0)
                return;

            // 2️⃣ Insert rooms + images
            // A missing supplier RoomId cannot be used as a shared primary key.
            foreach (var room in hotel.RoomDetails.Where(r => r.RoomId > 0).DistinctBy(r => r.RoomId))
            {
                // Insert room
                using (var roomCmd = new SqlCommand(@"
INSERT INTO HMS.HotelRoomsStatic
(HotelCode, RoomId, RoomName, RoomSize, RoomDescription)
VALUES (@H,@RID,@RN,@RS,@RD)", _connection, tx))
                {
                    roomCmd.Parameters.AddWithValue("@H", hotel.HotelCode);
                    roomCmd.Parameters.AddWithValue("@RID", room.RoomId);
                    roomCmd.Parameters.AddWithValue("@RN", room.RoomName ?? (object)DBNull.Value);
                    roomCmd.Parameters.AddWithValue("@RS", room.RoomSize ?? (object)DBNull.Value);
                    roomCmd.Parameters.AddWithValue("@RD", room.RoomDescription ?? (object)DBNull.Value);

                    await roomCmd.ExecuteNonQueryAsync();
                }

                // Insert room images
                if (room.ImageUrls == null || room.ImageUrls.Count == 0)
                    continue;

                int order = 1;
                foreach (var url in room.ImageUrls)
                {
                    if (string.IsNullOrWhiteSpace(url))
                        continue;

                    using var imgCmd = new SqlCommand(@"
INSERT INTO HMS.HotelRoomImages
(HotelCode, RoomId, ImageUrl, SortOrder)
VALUES (@H,@RID,@U,@O)", _connection, tx);

                    imgCmd.Parameters.AddWithValue("@H", hotel.HotelCode);
                    imgCmd.Parameters.AddWithValue("@RID", room.RoomId);
                    imgCmd.Parameters.AddWithValue("@U", url.Trim());
                    imgCmd.Parameters.AddWithValue("@O", order++);

                    await imgCmd.ExecuteNonQueryAsync();
                }
            }
        }

        //UpdateHotelDetailStatus
        private async Task UpdateHotelDetailStatus(TboHotelDetailsResponse data, SqlTransaction tx)
        {
            var hotel = data.HotelDetails?.FirstOrDefault();
            if (hotel == null)
                return;

            // 1️⃣ Delete old rooms and room images
            using (var cmd = new SqlCommand(
                "update HMS.Hotels set Detail_Updated=1 WHERE HotelCode = @H;",_connection, tx))
            {
                cmd.Parameters.AddWithValue("@H", hotel.HotelCode);
                await cmd.ExecuteNonQueryAsync();
            }
        }

    }

}



