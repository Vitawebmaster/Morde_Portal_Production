using CEMS.DTO;
using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace CEMS.DataAccess
{
    public class MasterDataAccess
    {
        public DataSet GetApprovalCount(String UserId)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@userid", UserId);
            try
            {

                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetApprovalCount", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetApprovalCountPerModule(String UserId, string hdnType)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@userid", UserId);
            spname[1] = new SqlParameter("@Type", hdnType);
            try
            {

                ds = DBConnection.ExecuteDataSetSPDB("Proc_MFPL_GetApprovalCountPerModule", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetCussrentStatus(string Uid)
        {

            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@userid", Uid);
          
            try
            {

                ds = DBConnection.ExecuteDataSetSPDB("Mfpl_GetCurrentStatus_chat", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetOnlineUsers(string UID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@userid", UID);
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(),CommandType.StoredProcedure,"MFPL_CHAT_ONLINEUSERS", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdateReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("PurchaseNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet UpdateGoodsReceiptReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("GoodsReceiptNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet CreateRoomForChat(string uID, string participantID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@InitiaterUserId", uID);
            spname[1] = new SqlParameter("@participantid", participantID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("MFPL_Chat_CreateRoomId", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet FillStatus()
        {
            DataSet ds = new DataSet();
          
            try
            {
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, "select id,status from ChatStatusMaster");
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int Updatestatus(string uID, string status)
        {
            int ds = 0;
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@ChatStatusId", status);
            spname[1] = new SqlParameter("@userid", uID);
            try
            {
                ds = DBConnection.ExecuteNonQuery("MFPL_Chat_UpdateuserStatus", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdateGoodsReceiptReversalReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("GRReversalNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet UpdatePaymentNotificationReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("PaymentNotificationNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdateStockDispositionReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("StockDispositionNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdatePIReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("PINotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet UpdateCustomerReturnReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("CustomerReturnNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public DataSet UpdateSalesOrderReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("SalesOrderNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdatePushToProcessReadStatus(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("PushProcessNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdateClaimsNo(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("UpdateClaimsNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet UpdateDiscountMatrix(string designationId, string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[2];
            spname[0] = new SqlParameter("@Did", designationId);
            spname[1] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("DiscountMatrixNotificationStatusRead_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public DataSet GetDealerID(string userid)
        {
            DataSet ds = new DataSet();
            SqlParameter[] spname = new SqlParameter[1];
            spname[0] = new SqlParameter("@userid", userid);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("Proc_GetDealerID_Notification", spname);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
    }
}
