using Newtonsoft.Json;

namespace WebApi.Models.HotelAPi
{
    public class GenerateVoucherRequest
    {
        public string EndUserIp { get; set; } = string.Empty;
        // Kept for wire compatibility; the supplier token is always replaced server-side.
        public string? TokenId { get; set; }
        public int BookingId { get; set; }
        // TBO's held-booking voucher flow accepts PANs by the PaxId returned from BookingDetail.
        public List<GenerateVoucherRoom>? HotelRoomsDetails { get; set; }
    }

    public sealed class GenerateVoucherRoom
    {
        public List<GenerateVoucherPassenger> HotelPassenger { get; set; } = new();
    }

    public sealed class GenerateVoucherPassenger
    {
        public int PaxId { get; set; }
        public string? PAN { get; set; }
    }
}
