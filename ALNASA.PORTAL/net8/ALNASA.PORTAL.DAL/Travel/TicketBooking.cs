using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ALNASA.PORTAL.BOL.Travel;
using ALNASA.PORTAL.BOL;
using System.Data;


namespace ALNASA.PORTAL.DAL.Travel
{
    public class TicketBooking
    {
        
        DBObject dbObject = null;
        public TicketBooking()
        { dbObject = new DBObject(); }

        public QueryResult Save(tTicketBookings ticketBooking)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_TicketBooking_Save";
                dbObject.Cmd.Parameters.Add("@TBID", SqlDbType.Int).Value = ticketBooking.TBID;
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = ticketBooking.CompanyId;
                dbObject.Cmd.Parameters.Add("@JourneyType", SqlDbType.Int).Value = ticketBooking.JourneyType;
                dbObject.Cmd.Parameters.Add("@BookingDate", SqlDbType.NVarChar).Value = ticketBooking.BookingDate;
                dbObject.Cmd.Parameters.Add("@SupplierType", SqlDbType.Int).Value = ticketBooking.SupplierType;
                dbObject.Cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = ticketBooking.SupplierId;
                dbObject.Cmd.Parameters.Add("@AgentId", SqlDbType.Int).Value = ticketBooking.AgentId;
                dbObject.Cmd.Parameters.Add("@LocationId", SqlDbType.Int).Value = ticketBooking.LocationId;
                dbObject.Cmd.Parameters.Add("@BookingTypeId", SqlDbType.Int).Value = ticketBooking.BookingTypeId;
                dbObject.Cmd.Parameters.Add("@AirLineId", SqlDbType.Int).Value = ticketBooking.AirLineId;
                dbObject.Cmd.Parameters.Add("@BSign", SqlDbType.NVarChar).Value = ticketBooking.BSign;
                dbObject.Cmd.Parameters.Add("@StaffSign", SqlDbType.NVarChar).Value = ticketBooking.StaffSign;
                dbObject.Cmd.Parameters.Add("@TourCode", SqlDbType.NVarChar).Value = ticketBooking.TourCode;
                dbObject.Cmd.Parameters.Add("@FareBasis", SqlDbType.NVarChar).Value = ticketBooking.FareBasis;
                dbObject.Cmd.Parameters.Add("@Trip", SqlDbType.NVarChar).Value = ticketBooking.Trip;
                dbObject.Cmd.Parameters.Add("@FlightClass", SqlDbType.NVarChar).Value = ticketBooking.FlightClass;
                dbObject.Cmd.Parameters.Add("@ReIssue", SqlDbType.NVarChar).Value = ticketBooking.ReIssue;
                dbObject.Cmd.Parameters.Add("@Amex", SqlDbType.NVarChar).Value = ticketBooking.Amex;
                dbObject.Cmd.Parameters.Add("@EmployeeNo", SqlDbType.NVarChar).Value = ticketBooking.EmployeeNo;
                dbObject.Cmd.Parameters.Add("@TravelDate", SqlDbType.NVarChar).Value = ticketBooking.TravelDate;
                dbObject.Cmd.Parameters.Add("@ReturnDate", SqlDbType.NVarChar).Value = ticketBooking.ReturnDate;
                dbObject.Cmd.Parameters.Add("@AirPNR", SqlDbType.NVarChar).Value = ticketBooking.AirPNR;
                dbObject.Cmd.Parameters.Add("@FlightNo", SqlDbType.NVarChar).Value = ticketBooking.FlightNo;
                dbObject.Cmd.Parameters.Add("@CRS", SqlDbType.NVarChar).Value = ticketBooking.CRS;
                dbObject.Cmd.Parameters.Add("@Sector", SqlDbType.NVarChar).Value = ticketBooking.Sector;
                dbObject.Cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar).Value = ticketBooking.Remarks;
                dbObject.Cmd.Parameters.Add("@TaxDetails", SqlDbType.NVarChar).Value = ticketBooking.TaxDetails;
                dbObject.Cmd.Parameters.Add("@FileName", SqlDbType.NVarChar).Value = ticketBooking.FileName;
                dbObject.Cmd.Parameters.Add("@AutoInv", SqlDbType.NVarChar).Value = ticketBooking.AutoInv;
                dbObject.Cmd.Parameters.Add("@LPONO", SqlDbType.NVarChar).Value = ticketBooking.LPONO;
                dbObject.Cmd.Parameters.Add("@PCC", SqlDbType.NVarChar).Value = ticketBooking.PCC;
                dbObject.Cmd.Parameters.Add("@GPNRNO", SqlDbType.NVarChar).Value = ticketBooking.GPNRNO;
                dbObject.Cmd.Parameters.Add("@IATANO", SqlDbType.NVarChar).Value = ticketBooking.IATANO;
                dbObject.Cmd.Parameters.Add("@NoOfSegment", SqlDbType.Int).Value = ticketBooking.NoOfSegment;
                dbObject.Cmd.Parameters.Add("@ROE", SqlDbType.Decimal).Value = ticketBooking.ROE;
                dbObject.Cmd.Parameters.Add("@PublishedFareAdult", SqlDbType.Decimal).Value = ticketBooking.PublishedFareAdult;
                dbObject.Cmd.Parameters.Add("@PublishedFareChild", SqlDbType.Decimal).Value = ticketBooking.PublishedFareChild;
                dbObject.Cmd.Parameters.Add("@PublishedFareInfant", SqlDbType.Decimal).Value = ticketBooking.PublishedFareInfant;
                dbObject.Cmd.Parameters.Add("@MarketFareAdult", SqlDbType.Decimal).Value = ticketBooking.MarketFareAdult;
                dbObject.Cmd.Parameters.Add("@MarketFareChild", SqlDbType.Decimal).Value = ticketBooking.MarketFareChild;
                dbObject.Cmd.Parameters.Add("@MarketFareInfant", SqlDbType.Decimal).Value = ticketBooking.MarketFareInfant;
                dbObject.Cmd.Parameters.Add("@TaxDetails1", SqlDbType.NVarChar).Value = ticketBooking.TaxDetails1;
                dbObject.Cmd.Parameters.Add("@Tax", SqlDbType.Decimal).Value = ticketBooking.Tax;
                dbObject.Cmd.Parameters.Add("@STDCommission", SqlDbType.Decimal).Value = ticketBooking.STDCommission;
                dbObject.Cmd.Parameters.Add("@SupplierFee", SqlDbType.Decimal).Value = ticketBooking.SupplierFee;
                dbObject.Cmd.Parameters.Add("@SupplierTotalAdult", SqlDbType.Decimal).Value = ticketBooking.SupplierTotalAdult;
                dbObject.Cmd.Parameters.Add("@SupplierTotalChild", SqlDbType.Decimal).Value = ticketBooking.SupplierTotalChild;
                dbObject.Cmd.Parameters.Add("@SupplierTotalInfant", SqlDbType.Decimal).Value = ticketBooking.SupplierTotalInfant;
                dbObject.Cmd.Parameters.Add("@SupplierAmountAdult", SqlDbType.Decimal).Value = ticketBooking.SupplierAmountAdult;
                dbObject.Cmd.Parameters.Add("@SupplierAmountChild", SqlDbType.Decimal).Value = ticketBooking.SupplierAmountChild;
                dbObject.Cmd.Parameters.Add("@SupplierAmountInfant", SqlDbType.Decimal).Value = ticketBooking.SupplierAmountInfant;
                dbObject.Cmd.Parameters.Add("@InputVatAdult", SqlDbType.Decimal).Value = ticketBooking.InputVatAdult;
                dbObject.Cmd.Parameters.Add("@InputVatChild", SqlDbType.Decimal).Value = ticketBooking.InputVatChild;
                dbObject.Cmd.Parameters.Add("@InputVatInfant", SqlDbType.Decimal).Value = ticketBooking.InputVatInfant;
                dbObject.Cmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = ticketBooking.ServiceFee;
                dbObject.Cmd.Parameters.Add("@ExtraEarning", SqlDbType.Decimal).Value = ticketBooking.ExtraEarning;
                dbObject.Cmd.Parameters.Add("@PaybackAmount", SqlDbType.Decimal).Value = ticketBooking.PaybackAmount;
                dbObject.Cmd.Parameters.Add("@CCCharges", SqlDbType.Decimal).Value = ticketBooking.CCCharges;
                dbObject.Cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = ticketBooking.Discount;
                dbObject.Cmd.Parameters.Add("@SellingTotalAdult", SqlDbType.Decimal).Value = ticketBooking.SellingTotalAdult;
                dbObject.Cmd.Parameters.Add("@SellingTotalChild", SqlDbType.Decimal).Value = ticketBooking.SellingTotalChild;
                dbObject.Cmd.Parameters.Add("@SellingTotalInfant", SqlDbType.Decimal).Value = ticketBooking.SellingTotalInfant;
                dbObject.Cmd.Parameters.Add("@OutputVatAdult", SqlDbType.Decimal).Value = ticketBooking.OutputVatAdult;
                dbObject.Cmd.Parameters.Add("@OutputVatChild", SqlDbType.Decimal).Value = ticketBooking.OutputVatChild;
                dbObject.Cmd.Parameters.Add("@OutputVatInfant", SqlDbType.Decimal).Value = ticketBooking.OutputVatInfant;
                dbObject.Cmd.Parameters.Add("@SellingPriceAdult", SqlDbType.Decimal).Value = ticketBooking.SellingPriceAdult;
                dbObject.Cmd.Parameters.Add("@SellingPriceChild", SqlDbType.Decimal).Value = ticketBooking.SellingPriceChild;
                dbObject.Cmd.Parameters.Add("@SellingPriceInfant", SqlDbType.Decimal).Value = ticketBooking.SellingPriceInfant;
                dbObject.Cmd.Parameters.Add("@ProfitAdult", SqlDbType.Decimal).Value = ticketBooking.ProfitAdult;
                dbObject.Cmd.Parameters.Add("@ProfitChild", SqlDbType.Decimal).Value = ticketBooking.ProfitChild;
                dbObject.Cmd.Parameters.Add("@ProfitInfant", SqlDbType.Decimal).Value = ticketBooking.ProfitInfant;
                dbObject.Cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = ticketBooking.CreatedBy;
                dbObject.Cmd.Parameters.Add("@PQRText", SqlDbType.NVarChar).Value = ticketBooking.PQRText;
                dbObject.Cmd.Parameters.Add("@PQRData", SqlDbType.NVarChar).Value = ticketBooking.PQRData;
                dbObject.Cmd.Parameters.Add("@SQRText", SqlDbType.NVarChar).Value = ticketBooking.SQRText;
                dbObject.Cmd.Parameters.Add("@SQRData", SqlDbType.NVarChar).Value = ticketBooking.SQRData;
                dbObject.Cmd.Parameters.Add("@NetSupplierAmount", SqlDbType.Decimal).Value = ticketBooking.NetSupplierAmount;
                dbObject.Cmd.Parameters.Add("@NetSellingPrice", SqlDbType.Decimal).Value = ticketBooking.NetSellingPrice;
                dbObject.Cmd.Parameters.Add("@CostCenterId", SqlDbType.Int).Value = ticketBooking.CostCenterId;
                dbObject.Cmd.Parameters.Add("@DueDate", SqlDbType.NVarChar).Value = ticketBooking.DueDate;
                dbObject.Cmd.Parameters.Add("@IsGST", SqlDbType.Bit).Value = ticketBooking.IsGST;
                dbObject.Cmd.Parameters.Add("@Input_TDS", SqlDbType.Decimal).Value = ticketBooking.Input_TDS;
                dbObject.Cmd.Parameters.Add("@Output_STDCommission", SqlDbType.Decimal).Value = ticketBooking.Output_STDCommission;
                dbObject.Cmd.Parameters.Add("@Output_TDS", SqlDbType.Decimal).Value = ticketBooking.Output_TDS;
                dbObject.Cmd.Parameters.Add("@Input_SGSTAdult", SqlDbType.Decimal).Value = ticketBooking.Input_SGSTAdult;
                dbObject.Cmd.Parameters.Add("@Input_SGSTChild", SqlDbType.Decimal).Value = ticketBooking.Input_SGSTChild;
                dbObject.Cmd.Parameters.Add("@Input_SGSTInfant", SqlDbType.Decimal).Value = ticketBooking.Input_SGSTInfant;
                dbObject.Cmd.Parameters.Add("@Output_SGSTAdult", SqlDbType.Decimal).Value = ticketBooking.Output_SGSTAdult;
                dbObject.Cmd.Parameters.Add("@Output_SGSTChild", SqlDbType.Decimal).Value = ticketBooking.Output_SGSTChild;
                dbObject.Cmd.Parameters.Add("@Output_SGSTInfant", SqlDbType.Decimal).Value = ticketBooking.Output_SGSTInfant;
                dbObject.Cmd.Parameters.Add("@Input_CGSTAdult", SqlDbType.Decimal).Value = ticketBooking.Input_CGSTAdult;
                dbObject.Cmd.Parameters.Add("@Input_CGSTChild", SqlDbType.Decimal).Value = ticketBooking.Input_CGSTChild;
                dbObject.Cmd.Parameters.Add("@Input_CGSTInfant", SqlDbType.Decimal).Value = ticketBooking.Input_CGSTInfant;
                dbObject.Cmd.Parameters.Add("@Output_CGSTAdult", SqlDbType.Decimal).Value = ticketBooking.Output_CGSTAdult;
                dbObject.Cmd.Parameters.Add("@Output_CGSTChild", SqlDbType.Decimal).Value = ticketBooking.Output_CGSTChild;
                dbObject.Cmd.Parameters.Add("@Output_CGSTInfant", SqlDbType.Decimal).Value = ticketBooking.Output_CGSTInfant;
                dbObject.Cmd.Parameters.Add("@Input_IGSTAdult", SqlDbType.Decimal).Value = ticketBooking.Input_IGSTAdult;
                dbObject.Cmd.Parameters.Add("@Input_IGSTChild", SqlDbType.Decimal).Value = ticketBooking.Input_IGSTChild;
                dbObject.Cmd.Parameters.Add("@Input_IGSTInfant", SqlDbType.Decimal).Value = ticketBooking.Input_IGSTInfant;
                dbObject.Cmd.Parameters.Add("@Output_IGSTAdult", SqlDbType.Decimal).Value = ticketBooking.Output_IGSTAdult;
                dbObject.Cmd.Parameters.Add("@Output_IGSTChild", SqlDbType.Decimal).Value = ticketBooking.Output_IGSTChild;
                dbObject.Cmd.Parameters.Add("@Output_IGSTInfant", SqlDbType.Decimal).Value = ticketBooking.Output_IGSTInfant;
                dbObject.Cmd.Parameters.Add("@SGST", SqlDbType.Decimal).Value = ticketBooking.SGST;
                dbObject.Cmd.Parameters.Add("@CGST", SqlDbType.Decimal).Value = ticketBooking.CGST;
                dbObject.Cmd.Parameters.Add("@IGST", SqlDbType.Decimal).Value = ticketBooking.IGST;
                dbObject.Cmd.Parameters.Add("@TDS", SqlDbType.Decimal).Value = ticketBooking.TDS;
                queryResult.ErrorNo = 0;
                dbObject.beginTrans();
                queryResult.RecordId = Convert.ToInt32(dbObject.Cmd.ExecuteScalar());

                foreach (tTicketBookingDetails tbDetails in ticketBooking.TicketBookingDetails)
                {
                    dbObject.Cmd.Parameters.Clear();
                    dbObject.Cmd.CommandText = "[Travel].[USP_TicketBookingDetail_Save]";
                    dbObject.Cmd.Parameters.Add("@TBDID", SqlDbType.Int).Value = 0;
                    dbObject.Cmd.Parameters.Add("@TBID", SqlDbType.Int).Value = queryResult.RecordId;
                    dbObject.Cmd.Parameters.Add("@PaxTypeId", SqlDbType.Int).Value = tbDetails.PaxTypeId;
                    dbObject.Cmd.Parameters.Add("@PaxName", SqlDbType.NVarChar).Value = tbDetails.PaxName;
                    dbObject.Cmd.Parameters.Add("@TicketNo", SqlDbType.NVarChar).Value = tbDetails.TicketNo;
                    dbObject.Cmd.Parameters.Add("@SupplierAmount", SqlDbType.Decimal).Value = tbDetails.SupplierAmount;
                    dbObject.Cmd.Parameters.Add("@SellingPrice", SqlDbType.Decimal).Value = tbDetails.SellingPrice;
                    dbObject.Cmd.ExecuteNonQuery();
                }

                if (queryResult.RecordId > 0) {
                    ////voucher posting - purchase
                    //dbObject.Cmd.Parameters.Clear();
                    //dbObject.Cmd.CommandText = "[Travel].[USP_Voucher_Ticket_Purchase]";
                    //dbObject.Cmd.Parameters.Add("@tbid", SqlDbType.Int).Value = queryResult.RecordId;
                    //dbObject.Cmd.Parameters.Add("@userid", SqlDbType.Int).Value = ticketBooking.CreatedBy;
                    //dbObject.Cmd.ExecuteNonQuery();

                    ////voucher posting - sales
                    //dbObject.Cmd.Parameters.Clear();
                    //dbObject.Cmd.CommandText = "[Travel].[USP_Voucher_Ticket_Sales]";
                    //dbObject.Cmd.Parameters.Add("@tbid", SqlDbType.Int).Value = queryResult.RecordId;
                    //dbObject.Cmd.Parameters.Add("@userid", SqlDbType.Int).Value = ticketBooking.CreatedBy;
                    //dbObject.Cmd.ExecuteNonQuery();
                }
                dbObject.commitTrans();
            }
            catch (Exception ex)
            {
                dbObject.rollBackTrans();
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.TicketBooking.Save";
            }
            return queryResult;
        }

        public QueryResult GetDataById(int Id)
        {
            QueryResult queryResult = new QueryResult();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_TicketBooking_SelById";
                dbObject.Cmd.Parameters.Add("@TBID", SqlDbType.Int).Value = Id;
                queryResult.ErrorNo = 0;
                DataSet oDs = new DataSet();
                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);

                tTicketBookings ticketBooking = new tTicketBookings();
                ticketBooking = oDs.Tables[0].ToList<tTicketBookings>()[0];
                ticketBooking.TicketBookingDetails = oDs.Tables[1].ToList<tTicketBookingDetails>();
                queryResult.OtherData = ticketBooking;
            }
            catch (Exception ex)
            {
                queryResult.ErrorDesc = ex.Message;
                queryResult.ErrorNo = -1;
                queryResult.ErrorFunction = " Travel.DAL.TicketBooking.GetDataById";
            }
            return queryResult;
        }

        public DataSet GetTicketBookings(int companyId, string language)
        {
            DataSet oDs = new DataSet();
            try
            {
                dbObject.Cmd.Connection.ConnectionString = dbObject.GetConnStr();
                dbObject.Cmd.CommandType = CommandType.StoredProcedure;
                dbObject.Cmd.CommandText = "Travel.USP_TicketBooking_SellAll";
                dbObject.Cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                dbObject.Cmd.Parameters.Add("@Language", SqlDbType.NVarChar).Value = language;

                dbObject.Da.SelectCommand = dbObject.Cmd;
                dbObject.Da.Fill(oDs);
            }
            catch (Exception ex)
            {
            }
            return oDs;
        }
    }
}

