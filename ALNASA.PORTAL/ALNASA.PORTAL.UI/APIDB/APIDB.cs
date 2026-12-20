//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace ALNASA.PORTAL.UI.APIDB
//{
//    public class APIDB
//    {
//        public DataTable viewData(mflight_destination_Class mflight_destination_Class, string type, string cond)
//        {
//            SqlCommand sqlCommand = addParameter(mflight_destination_Class, type, cond);
//            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
//            sqlDataAdapter.SelectCommand = sqlCommand;
//            DataSet dataSet = new DataSet();
//            try
//            {
//                sqlDataAdapter.Fill(dataSet, "viewmflight_destination");
//                return dataSet.Tables["viewmflight_destination"];
//            }
//            catch
//            {
//                throw;
//            }
//            finally
//            {
//                sqlCommand.Dispose();
//                conn = connobj.closeConnection();
//            }
//        }
//    }
//}