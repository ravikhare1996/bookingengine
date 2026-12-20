using System;
using System.Collections.Generic;

namespace WebApi.Models
{
    public class InvoiceDatacls
    {
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string PNR { get; set; }
        public BilledByDetails BilledBy { get; set; }
        public BilledToDetails BilledTo { get; set; }
        public List<PassengerDetails> Passengers { get; set; } = new List<PassengerDetails>();
        public FareDetailscls FareDetails { get; set; }
        public List<GstDetail> GstDetails { get; set; } = new List<GstDetail>();
        public List<PassengerGstDetail> PassengerGstDetails { get; set; } = new List<PassengerGstDetail>();
        public List<string> TermsAndConditions { get; set; } = new List<string>();
    }

    public class BilledByDetails
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Phone { get; set; }
        public string State { get; set; }
        public string GSTIN { get; set; }
        public string CINumber { get; set; }
        public string PAN { get; set; }
    }

    public class BilledToDetails
    {
        public string CompanyName { get; set; }
        public string OwnerName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string State { get; set; }
        public string PAN { get; set; }
        public string Email { get; set; }
        public string GSTNumber { get; set; }
        
    }

    public class PassengerDetails
    {
        public int SNo { get; set; }
        public string TicketNo { get; set; }
        public string Sector { get; set; }
        public string Flight { get; set; }
        public string PaxName { get; set; }
        public string Type { get; set; } // Adult/Child
        public string Class { get; set; }
        public decimal Fare { get; set; }
        // ... Taxes logic can be complex, adding default placeholders if not in DB
        public decimal OTTax { get; set; }
        public decimal K3GST { get; set; }
        public decimal YQTax { get; set; }
        public decimal YRTax { get; set; }
        public decimal BagCh { get; set; }
        public decimal MealCh { get; set; }
        public decimal SeatCh { get; set; }
        public decimal ServiceCharges { get; set; }
        public decimal GlobalPrCh { get; set; }
        // Flight Details needed for Sector/Flight column
        public string AirlineName { get; set; }
        public string DepDate { get; set; }
        public string ArrDate { get; set; }
    }

    public class FareDetailscls
    {
        public decimal Gross { get; set; }
        public decimal CommissionEarned { get; set; }
        public decimal TraFee { get; set; }
        public decimal TdsDeducted { get; set; }
        public decimal Cgst { get; set; }
        public decimal Sgst { get; set; }
        public decimal Igst { get; set; }
        public decimal NetAmount { get; set; }
        public decimal NetReceivable { get; set; }
        public string AmountInWords { get; set; }
        // Helpers
        public decimal YqTax { get; set; }
    }

    public class GstDetail
    {
        public string ServiceDescription { get; set; }
        public string SAC { get; set; }
        public decimal TaxableValue { get; set; }
        public decimal CgstRate { get; set; }
        public decimal SgstRate { get; set; }
        public decimal IgstRate { get; set; }
        public decimal Total { get; set; }
    }

    public class PassengerGstDetail
    {
        public string LeadPaxName { get; set; }
        public string GstNumber { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string CompanyName { get; set; }
    }
}