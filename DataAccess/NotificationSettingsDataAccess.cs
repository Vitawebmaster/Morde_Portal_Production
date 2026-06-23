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
    public class NotificationSettingsDataAccess
    {
        public DataSet FillGrid(string userId)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_NotificationSettings";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@userid", userId);
                sp_para[1] = new SqlParameter("@Operations", "BindNormalGrid");
                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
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

        public DataSet Getusername()
        {
            DataSet ds1 = new DataSet();
            string strQuery = @"SELECT '0' as UserID,'Select' as Name
                                union
                                SELECT um.UserID,um.Name FROM UserMaster um
                              WHERE um.DealerID=1 AND um.UserID<>1";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetDesignationname()
        {
            DataSet ds1 = new DataSet();
            string strQuery = @"SELECT '0' as DesignationID,'Select' as Designations
                                union
                                SELECT dm.DesignationID,dm.Designations FROM DesignationsMaster dm";
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet GetusernameByDesignation(string selectedValue)
        {
            DataSet ds1 = new DataSet();
            string wheretext = "";

            if(selectedValue!="")
            {
                wheretext = @" and DesignationID = " + selectedValue  + "";
            }
            string strQuery = @"SELECT '0' as UserID,'Select' as Name
                                union
                                SELECT um.UserID,um.Name FROM UserMaster um
                              WHERE um.DealerID=1 AND um.UserID<>1 "  + wheretext ;
            try
            {
                ds1 = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.Text, strQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds1;
        }

        public DataSet FillGrid1(string userid, string id)
        {
            try
            {
                DataSet ds = new DataSet();
                string strQuery = "Proc_MFPL_NotificationSettings";
                SqlParameter[] sp_para = new SqlParameter[3];
                sp_para[0] = new SqlParameter("@userid", userid);
                sp_para[1] = new SqlParameter("@id", id);
                sp_para[2] = new SqlParameter("@Operations", "BindData");
                try
                {
                    ds = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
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

        //public int ResetValuesMyNotification(string selectedValue)
        //{
        //    try
        //    {
        //        int ds = 0;
        //        string strQuery = "proc_MFPL_UPDATE_NotificationSettings_ByUserid";
        //        SqlParameter[] sp_para = new SqlParameter[2];
        //        sp_para[0] = new SqlParameter("@UserId", selectedValue);
        //        sp_para[1] = new SqlParameter("@operation", "Reset");
        //        try
        //        {
        //            ds = DBConnection.ExecuteNonQuery(strQuery, sp_para);
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //        return ds;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        public int ResetValues(string selectedValue)
        {
            try
            {
                int ds = 0;
                string strQuery = "proc_MFPL_UPDATE_NotificationSettings_ByAdmin";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@UserId", selectedValue);
                sp_para[1] = new SqlParameter("@operation", "Reset");
                try
                {
                    ds = DBConnection.ExecuteNonQuery(strQuery, sp_para);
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

        //public int SetValuesMyNotification(string userid, string ckbox_Email, string ckbox_SMS, string ckbox_Web, string id)
        //{
        //    try
        //    {
        //        int ds = 0;
        //        string strQuery = "proc_MFPL_UPDATE_NotificationSettings_ByUserid";
        //        SqlParameter[] sp_para = new SqlParameter[6];
        //        sp_para[0] = new SqlParameter("@UserId", userid);
        //        sp_para[1] = new SqlParameter("@EmailNotification", ckbox_Email);
        //        sp_para[2] = new SqlParameter("@SMSNotification", ckbox_SMS);
        //        sp_para[3] = new SqlParameter("@WebNotification", ckbox_Web);
        //        sp_para[4] = new SqlParameter("@id", id);
        //        sp_para[5] = new SqlParameter("@operation", "Update");
        //        try
        //        {
        //            ds = DBConnection.ExecuteNonQuery(strQuery, sp_para);
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //        return ds;
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

        public int SetValues(string userid, string ckboxEmail, string ckboxSMS, string ckboxWeb, string id,string UpdatedBy)
        {
            try
            {
                int ds = 0;
                string strQuery = "proc_MFPL_UPDATE_NotificationSettings_ByAdmin";
                SqlParameter[] sp_para = new SqlParameter[7];
                sp_para[0] = new SqlParameter("@UserId", userid);
                sp_para[1] = new SqlParameter("@EmailNotification", ckboxEmail);
                sp_para[2] = new SqlParameter("@SMSNotification", ckboxSMS);
                sp_para[3] = new SqlParameter("@WebNotification", ckboxWeb);
                sp_para[4] = new SqlParameter("@id", id);
                sp_para[5] = new SqlParameter("@operation", "Update");
                sp_para[6] = new SqlParameter("@UpdatedBy", UpdatedBy);
                try
                {
                    ds = DBConnection.ExecuteNonQuery(strQuery, sp_para);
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
    }
}
