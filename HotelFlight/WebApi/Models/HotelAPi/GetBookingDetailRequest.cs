using Newtonsoft.Json;

namespace WebApi.Models.HotelAPi
{
    public class GetBookingDetailRequest : System.ComponentModel.DataAnnotations.IValidatableObject
    {
        public string EndUserIp { get; set; } = string.Empty;
        public string? TokenId { get; set; }

        public int? BookingId { get; set; }
        public string? ConfirmationNo { get; set; }
        public string? TraceId { get; set; }

        public string? ClientReferenceNo { get; set; }

        // Required only if using ConfirmationNo
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> Validate(System.ComponentModel.DataAnnotations.ValidationContext validationContext)
        {
            if (BookingId.HasValue && BookingId.Value <= 0)
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("BookingId must be greater than zero.", new[] { nameof(BookingId) });
            if (!System.Net.IPAddress.TryParse(EndUserIp, out var ip) ||
                ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("EndUserIp must be a valid IPv4 address.", new[] { nameof(EndUserIp) });

            if (!BookingId.HasValue && string.IsNullOrWhiteSpace(ConfirmationNo) &&
                string.IsNullOrWhiteSpace(TraceId) && string.IsNullOrWhiteSpace(ClientReferenceNo))
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("Provide BookingId, ConfirmationNo, TraceId, or ClientReferenceNo.");

            if (!string.IsNullOrWhiteSpace(ConfirmationNo) &&
                (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName)))
                yield return new System.ComponentModel.DataAnnotations.ValidationResult("FirstName and LastName are required when using ConfirmationNo.");
        }
    }
}
