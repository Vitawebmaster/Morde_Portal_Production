using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEMS.DataAccess
{
   public class NotificationDataAccess
    {
        public DataSet Getnotifications(string UserId)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@userid", UserId);
            try
            {

                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetApprovalCount_notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

     

        public DataSet GetnotificationDetails(string userId , string Type)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Type", Type);
        
            try
            {

                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetApprovalCountPerModule_notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int TempDeletePo(string userId, string Designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", Designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("PurchaseNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int TempDeleteGoodsReceipt(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("GoodsReceiptNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int TempDeleteGRReversal(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("GRReversalNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int TempDeletePaymentNotification(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("PaymentNotificationNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int TempDeleteStockDisposition(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("StockDispositionNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int TempDeletePI(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("PINotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }


        public int TempDeleteCustomerReturn(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("CustomerReturnNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        

        public int TempDeleteSalesOrder(string userId, string designation,string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("SalesOrderNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }

        public int TempDeletePushProcess(string userId, string designation, string No)
        {
            int ds = 0;

            SqlParameter[] spname = new SqlParameter[3];
            spname[0] = new SqlParameter("@userid", userId);
            spname[1] = new SqlParameter("@Did", designation);
            spname[2] = new SqlParameter("@No", No);
            try
            {
                ds = DBConnection.ExecuteNonQuery("PushProcessNotificationDelete_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }

            return ds;
        }
    }
}
