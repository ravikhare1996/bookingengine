using System.ComponentModel.DataAnnotations;
namespace WebApi.Models.HotelAPi;

public class PreBookRequest : IValidatableObject
{
    [Required, StringLength(4096)]
    public string BookingCode { get; set; } = "";
    // Optional UI comparison only. Supplier amounts remain authoritative.
    public decimal? ExpectedSellingPrice { get; set; }
    public string? ExpectedCurrency { get; set; }
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(BookingCode)) yield return new ValidationResult("BookingCode is required.");
        if (ExpectedSellingPrice < 0) yield return new ValidationResult("ExpectedSellingPrice cannot be negative.");
        if (ExpectedSellingPrice.HasValue != !string.IsNullOrWhiteSpace(ExpectedCurrency))
            yield return new ValidationResult("Provide ExpectedSellingPrice and ExpectedCurrency together.");
        if (ExpectedCurrency != null && (ExpectedCurrency.Length != 3 || !ExpectedCurrency.All(char.IsAsciiLetter)))
            yield return new ValidationResult("ExpectedCurrency must be a three-letter currency code.");
    }
}
