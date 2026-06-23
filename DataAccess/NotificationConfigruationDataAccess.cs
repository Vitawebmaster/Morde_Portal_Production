using CEMS.Utility.DataAccessUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class NotificationConfigruationDataAccess
    {
        public DataSet TransactionName()
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[1];
            parameter[0] = new SqlParameter("@operation", "DropDown");
            string strQuery = "proc_mfpl_NotificationConfigTransactionName";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }
            catch
            {

            }

            return dsDetails;
        }

        public DataSet UserName()
        {
            DataSet dsDetails = new DataSet();
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@operation", "DropDown");
            parameter[1] = new SqlParameter("@DealerID", "1");
            string strQuery = "proc_mfpl_NotificationConfigUserName";
            try
            {
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, parameter);
            }
            catch
            {

            }

            return dsDetails;
        }

        public DataSet GetFillTransactionName()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_mfpl_NotificationConfigTransactionName";
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }

        public DataSet GetExistingProvision(string AccessModuleID,string UserID)
        {
            string andText = "";
            if (UserID != "")
            {
                andText = " and UserID=" + UserID  ;
            }
            DataSet Ds = new DataSet();
            string Query = "select WebNotification,EmailNotification,SmsNotification from NotificationConfigruation where TransactionId= " + AccessModuleID + andText;
            try
            {
                Ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, Query);
            }
            catch (Exception)
            {
                throw;
            }

            return Ds;
        }

        public DataSet ActivateNotificationConfig(string AccessModuleID, string UserID, string ChkwebNotification, string chkEmailNotification, string chkSmsNotification)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_NotificationConfigInsert";
                SqlParameter[] sp_para = new SqlParameter[5];
                sp_para[0] = new SqlParameter("@AccessModuleID", AccessModuleID);
                sp_para[1] = new SqlParameter("@UserID", UserID);
                sp_para[2] = new SqlParameter("@IsWebNotification", ChkwebNotification);
                sp_para[3] = new SqlParameter("@IsEmailNotification", chkEmailNotification);
                sp_para[4] = new SqlParameter("@IsSmsNotification", chkSmsNotification);

                try
                {
                    ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
                }
                catch (Exception)
                {
                    throw;
                }
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public DataSet GetFillGridview(string UserId)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_mfpl_NotificationConfigViewGridView";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@UserID", UserId);
            try
            {
                DatasetName = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, sp_para);
            }
            catch (Exception)
            {

                throw;
            }
            return DatasetName;
        }
    }
}
