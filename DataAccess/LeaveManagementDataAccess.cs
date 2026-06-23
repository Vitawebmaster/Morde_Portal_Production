using CEMS.DTO;
using CEMS.IDataAccess;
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
   public class LeaveManagementDataAccess
    {
        public DataSet LeaveInfo(string uID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", uID);
            param[1] = new SqlParameter("@Operation", "LeaveInfo");
            
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_LeaveApplication_Web", param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public DataSet MyLeaveRequest(string uID)
        {
            DataSet ds = new DataSet();
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", uID);
            param[1] = new SqlParameter("@Operation", "MyLeaveRequest");

            try
            {
                ds = DBConnection.ExecuteDataSetSPDB("proc_CEMSRevamp_DML_MyLeaveRequest_Web", param);
            }
            catch (Exception)
            {

                throw;
            }
            return ds;
        }

        public bool UpdateLeaveStatus(string leaveID, string Status)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_MyLeaveRequest_Web";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@LeaveID", leaveID);
            param[1] = new SqlParameter("@Status", Status);
            param[2] = new SqlParameter("@Operation", "UpdateLeaveStatus");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param);
            }
            catch (Exception)
            {
                throw;
            }
            if (RowsAffected > 0)
            {
                result = true;
            }
            return result;
        }
    }
}
