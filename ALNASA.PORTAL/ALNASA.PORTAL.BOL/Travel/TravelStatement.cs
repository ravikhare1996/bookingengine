using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALNASA.PORTAL.BOL.Travel
{
    public class TravelStatement
    {
        public Int64 SLNO { get; set; }
        public string InvoiceDate { get; set; }
        public string InvoiceNo { get; set; }
        public string IssuedDate { get; set; }
        public string PaxType { get; set; }
        public string PaxName { get; set; }
        public string Sector { get; set; }
        public Int32 NoOfSegment { get; set; }
        public string FareBasis { get; set; }
        public string TourCode { get; set; }
        public string PCC { get; set; }
        public string IATANO { get; set; }
        public string Airline { get; set; }
        public string AirLineCode { get; set; }
        public string TicketNo { get; set; }
        public string AirPNR { get; set; }
        public string StaffSign { get; set; }
        public string ClientName { get; set; }
        public string FlightClass { get; set; }
        public string FlightNo { get; set; }
        public string TravelDate { get; set; }
        public string ReturnDate { get; set; }
        public string CostCenter { get; set; }
        public string Remarks { get; set; }
        public string DueDate { get; set; }
        public string UserName { get; set; }
        public string JourneyType { get; set; }
        public string LocationName { get; set; }
        public decimal MarketFare { get; set; }
        public decimal Tax { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal SupplierFee { get; set; }
        public decimal OutputVat { get; set; }
        public decimal InputVat { get; set; }
        public decimal STDCommission { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
        public decimal Discount { get; set; }
        public decimal SupFeesPlusVat { get; set; }

        public decimal Output_STDCommission { get; set; }
        public decimal Output_TDS { get; set; }
        public decimal Output_SGST { get; set; }
        public decimal Output_CGST { get; set; }
        public decimal Output_IGST { get; set; }

        public decimal Input_STDCommission { get; set; }
        public decimal Input_TDS { get; set; }
        public decimal Input_SGST { get; set; }
        public decimal Input_CGST { get; set; }
        public decimal Input_IGST { get; set; }
    }
}
