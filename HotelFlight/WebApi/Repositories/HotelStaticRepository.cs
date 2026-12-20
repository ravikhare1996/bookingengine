using Microsoft.Data.SqlClient;
using WebApi.Models.HotelDetail;

namespace WebApi.Repositories
{
    public class HotelStaticRepository
    {
        private readonly string _connectionString;

        public HotelStaticRepository(IConfiguration config)
        {
            _connectionString =
                config.GetConnectionString("ConnStr")!;
        }

        public async Task<HotelStaticDto?> GetHotelAsync(long hotelCode)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var hotel = new HotelStaticDto { HotelCode = hotelCode };

            // Master
            var cmd = new SqlCommand(@"
SELECT h.HotelName, h.HotelRating, h.Address, d.Description, h.Latitude, h.Longitude, h.CountryCode, h.CountryName, c.CityName, d.HotelPolicy
FROM HMS.Hotels h
LEFT JOIN HMS.Cities c ON c.City_Id = h.City_ID
LEFT JOIN HMS.HotelDescription d ON h.HotelCode = d.HotelCode AND d.Language = 'EN'
WHERE h.HotelCode = @H", conn);

            cmd.Parameters.AddWithValue("@H", hotelCode);

            using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync())
                return null;

            hotel.HotelName = r.GetString(0);
            hotel.HotelRating = r.GetInt32(1);
            hotel.Address = r.IsDBNull(2) ? "" : r.GetString(2);
            hotel.Description = r.IsDBNull(3) ? null : r.GetString(3);
            hotel.Latitude = decimal.TryParse(r["Latitude"].ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lat) ? lat : null;
            hotel.Longitude = decimal.TryParse(r["Longitude"].ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lon) ? lon : null;
            hotel.CountryCode = r["CountryCode"] is DBNull ? null : r["CountryCode"].ToString();
            hotel.CountryName = r["CountryName"] is DBNull ? null : r["CountryName"].ToString();
            hotel.CityName = r["CityName"] is DBNull ? null : r["CityName"].ToString();
            hotel.Policies = r["HotelPolicy"] is DBNull ? null : r["HotelPolicy"].ToString();
            r.Close();

            hotel.Images = await LoadListAsync(
                conn,
                "SELECT ImageUrl FROM HMS.HotelImages WHERE HotelCode=@H ORDER BY SortOrder",
                hotelCode);

            hotel.Facilities = await LoadListAsync(
                conn,
                "SELECT FacilityName FROM HMS.HotelFacilities WHERE HotelCode=@H",
                hotelCode);

            hotel.Attractions = await LoadListAsync(
                conn,
                "SELECT AttractionName FROM HMS.HotelAttractions WHERE HotelCode=@H",
                hotelCode);

            hotel.Rooms = await LoadRoomsAsync(conn, hotelCode);

            return hotel;
        }

        private async Task<List<string>> LoadListAsync(
            SqlConnection conn,
            string sql,
            long id)
        {
            var list = new List<string>();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@H", id);
            using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                list.Add(r.GetString(0));
            return list;
        }

        private async Task<List<StaticRoomDto>> LoadRoomsAsync(
            SqlConnection conn,
            long hotelCode)
        {
            var rooms = new List<StaticRoomDto>();

            var cmd = new SqlCommand(@"
SELECT RoomId, RoomName, RoomSize, RoomDescription
FROM HMS.HotelRoomsStatic
WHERE HotelCode=@H", conn);

            cmd.Parameters.AddWithValue("@H", hotelCode);

            using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                rooms.Add(new StaticRoomDto
                {
                    RoomId = r.GetInt32(0),
                    RoomName = r.GetString(1),
                    RoomSize = r.IsDBNull(2) ? null : r.GetString(2),
                    RoomDescription = r.IsDBNull(3) ? null : r.GetString(3)
                });
            }
            r.Close();

            foreach (var room in rooms)
            {
                using var imagesCmd = new SqlCommand("SELECT ImageUrl FROM HMS.HotelRoomImages WHERE HotelCode=@Hotel AND RoomId=@Room ORDER BY SortOrder", conn);
                imagesCmd.Parameters.AddWithValue("@Hotel", hotelCode);
                imagesCmd.Parameters.AddWithValue("@Room", room.RoomId);
                using var imagesReader = await imagesCmd.ExecuteReaderAsync();
                while (await imagesReader.ReadAsync()) room.Images.Add(imagesReader.GetString(0));
            }

            return rooms;
        }
    }

}
