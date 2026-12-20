using Newtonsoft.Json; 
using System.Collections.Generic;

namespace WebApi.Models.HotelAPi
{
    public class GetHotelResultResponse
    {
        [JsonProperty("Status")]
        public Status Status { get; set; }

        public string Error { get; set; }
        public string TraceId { get; set; }

        [JsonProperty("HotelResult")]
        public List<HotelResult> Hotels { get; set; }
    }

    public class Status
    {
        [JsonProperty("Code")]
        public int Code { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }
    }

    
    public class HotelResult
    {
        [JsonProperty("HotelCode")]
        public string HotelCode { get; set; }

        [JsonProperty("Currency")]
        public string Currency { get; set; }

        [JsonProperty("Rooms")]
        public List<Room> Rooms { get; set; }
    }

    
    public class Room
    {
        [JsonProperty("Name")]
        public List<string> Name { get; set; }

        [JsonProperty("BookingCode")]
        public string BookingCode { get; set; }

        [JsonProperty("Inclusion")]
        public string Inclusion { get; set; }

        [JsonProperty("DayRates")]
        public List<List<DayRate>> DayRates { get; set; }

        [JsonProperty("TotalFare")]
        public double TotalFare { get; set; }

        [JsonProperty("TotalTax")]
        public double TotalTax { get; set; }

        [JsonProperty("RoomPromotion")]
        public List<string> RoomPromotion { get; set; }

        [JsonProperty("CancelPolicies")]
        public List<CancelPolicy> CancelPolicies { get; set; }

        [JsonProperty("MealType")]
        public string MealType { get; set; }

        [JsonProperty("IsRefundable")]
        public bool IsRefundable { get; set; }

        [JsonProperty("WithTransfers")]
        public bool WithTransfers { get; set; }

        [JsonProperty("Supplements")]
        public List<List<Supplement>> Supplements { get; set; }

       
        [JsonProperty("BeddingGroup")]
        public string BeddingGroup { get; set; }
    }

  
    public class DayRate
    {
        
        [JsonProperty("BasePrice")]
        public double BasePrice { get; set; }
    }

   
    public class CancelPolicy
    {
        [JsonProperty("FromDate")]
        public string FromDate { get; set; }

     
        [JsonProperty("ChargeType")]
        public string ChargeType { get; set; }

       
        [JsonProperty("CancellationCharge")]
        public double CancellationCharge { get; set; }
    }

    
    public class Supplement
    {
        [JsonProperty("SupplementId")]
        public string? SupplementId { get; set; }
        [JsonProperty("Index")]
        public int Index { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Price")]
        public double Price { get; set; }

        [JsonProperty("Currency")]
        public string Currency { get; set; }
    }
}
