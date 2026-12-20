//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace ALNASA.PORTAL.UI.APIFlightDestination
//{
//    public class ApiFlightDestination
//    {
//        public SqlCommand addParameter(mflight_destination_Class mflight_destination_Class, string type, string cond)
//        {
//            string value = ((Session["uid"] != null) ? Session["uid"].ToString() : "0");
//            conn = connobj.makeConnection();
//            SqlCommand sqlCommand = new SqlCommand("SP_mflight_destination", conn);
//            sqlCommand.Parameters.AddWithValue("@nFDestinationID", mflight_destination_Class.nFDestinationID);
//            sqlCommand.Parameters.AddWithValue("@sFDestination", mflight_destination_Class.sFDestination);
//            sqlCommand.Parameters.AddWithValue("@sFDCode", mflight_destination_Class.sFDCode);
//            sqlCommand.Parameters.AddWithValue("@sCountry", mflight_destination_Class.sCountry);
//            sqlCommand.Parameters.AddWithValue("@nCreatedID", value);
//            sqlCommand.Parameters.AddWithValue("@nModifiedID", value);
//            sqlCommand.Parameters.AddWithValue("@Type", type);
//            sqlCommand.Parameters.AddWithValue("@Cond", cond);
//            sqlCommand.CommandType = CommandType.StoredProcedure;
//            return sqlCommand;
//        }
//    }
//}