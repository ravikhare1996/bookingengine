using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace WebApi.Models
{
    public class HotelInvoiceData
    {
        public string InvoiceTitle { get; set; } = "PROFORMA INVOICE";
        [Required]
        public string? ReservationNo { get; set; }
        public string? BookingDate { get; set; } // "Booked on: 06/01/2026"

        [Required]
        public HotelDetails? Hotel { get; set; }
        [Required]
        public GuestDetails? PrimaryGuest { get; set; }

        [Required]
        public BookingSummary? BookingDetails { get; set; }

        [Required, MinLength(1), MaxLength(200)]
        public List<RoomPriceDetail>? RoomBreakup { get; set; }
        public InvoiceTotals? Totals { get; set; }

        public string? FooterText { get; set; } // "We are looking forward..."
        public string? CancellationPolicy { get; set; }
        public string InvoiceNumber { get; set; } = "";
    }

    public class HotelDetails
    {
        public string? Name { get; set; } // "Mina International Hotel"
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; } // Optional based on image text "booking through our hotel's website"
    }

    public class GuestDetails
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? GuestNote { get; set; }
        public string? CompanyName { get; set; }
        public string? GSTIN { get; set; }
    }

    public class BookingSummary
    {
        public string? CheckInDate { get; set; } // "02/01/2026"
        public string? CheckInTime { get; set; } // "11:00"
        public string? CheckOutDate { get; set; } // "04/01/2026"
        public string? CheckOutTime { get; set; } // "12:00"
        public int? Nights { get; set; }
        public string? RoomSummary { get; set; } // "Single Room x 3"
        public string? PaxSummary { get; set; } // "Adult 2, Child 0"
    }

    public class RoomPriceDetail
    {
        public string? RoomType { get; set; } // "Single Room ( AP American Plan )" - Headers often grouped
        // If multiple rows:
        public string? RoomName { get; set; } // "Room" column? Or is it empty? Image shows blank under Room column for sub-rows? 
                                              // Actually unique rows look like: "4600.00 | 0.00 | ... "
                                              // Let's assume the table has rows.

        public decimal? RoomRate { get; set; }
        public decimal? ExtraAdult { get; set; }
        public decimal? ExtraChild { get; set; }
        public decimal? ExtraCharges { get; set; }
        public decimal? Discount { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Payments { get; set; }
        public decimal? Refund { get; set; }
        public decimal? AmountInclTax { get; set; }
    }

    public class InvoiceTotals
    {
        public decimal? TotalRoomPriceExclTax { get; set; }
        public decimal? TotalDiscount { get; set; }
        public decimal? Refund { get; set; }
        public decimal? TotalExtraCharges { get; set; }
        public decimal? TotalTax { get; set; }
        public decimal? TotalAmountInclTax { get; set; }
        public decimal? TotalPaidAmount { get; set; }
        public decimal? PayAtHotel { get; set; }
    }
}


