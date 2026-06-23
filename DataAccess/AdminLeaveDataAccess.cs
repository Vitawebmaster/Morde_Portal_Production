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

namespace CEMS.DataAccess
{
   public class AdminLeaveDataAccess :IAdminLeaveDataAccess
    {
       public DataSet FillDataInGrid()
       {
           DataSet ds = new DataSet();
           string strQuery = "proc_CEMSRevamp_DML_AdminLeave_Web";
           SqlParameter[] param = new SqlParameter[1];
           param[0] = new SqlParameter("@Operation", "FillGrid");
           
           try
           {
               ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
           }
           catch (Exception)
           {
               throw;
           }
           return ds;
       }

       public DataSet CheckData(AdminLeaveDTO adminLeaveDTO)
       {
           DataSet ds = new DataSet();
           string strQuery = "proc_CEMSRevamp_DML_AdminLeave_Web";
           SqlParameter[] param = new SqlParameter[2];
           param[0] = new SqlParameter("@TypeOfLeaveName", adminLeaveDTO.TypeOfLeave);
           param[1] = new SqlParameter("@Operation", "CheckRecord");
           try
           {
               ds = DBConnection.ExecuteDataSetSPDB(strQuery, param);
           }
           catch (Exception)
           {
               throw;
           }
           return ds;
       }

       public bool AddAdminLeave(AdminLeaveDTO adminLeaveDTO)
       {
           bool result = false;
           int RowsAffected = 0;
           string strQuery = "proc_CEMSRevamp_DML_AdminLeave_Web";
           SqlParameter[] param = new SqlParameter[4];
           param[0] = new SqlParameter("@TypeOfLeave", adminLeaveDTO.TypeOfLeave);
           param[1] = new SqlParameter("@Description", adminLeaveDTO.Description);
           param[2] = new SqlParameter("@EligibleDays", adminLeaveDTO.EligibleDays);
           param[3] = new SqlParameter("@Operation", "AddLeave");
           try
           {
               RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery, param);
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

        public bool Update(AdminLeaveDTO adminLeaveDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_AdminLeave_Web";

            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@LeaveType_ID", adminLeaveDTO.LeaveTypeID);
            param[1] = new SqlParameter("@TypeOfLeave", adminLeaveDTO.TypeOfLeave);
            param[2] = new SqlParameter("@Description", adminLeaveDTO.Description);
            param[3] = new SqlParameter("@EligibleDays", adminLeaveDTO.EligibleDays);
            param[4] = new SqlParameter("@Operation", "UpdateLeaveType");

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
       
        public bool Delete(AdminLeaveDTO adminLeaveDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_AdminLeave_Web";

            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@LeaveType_ID", adminLeaveDTO.LeaveTypeID);
            param[1] = new SqlParameter("@Operation", "DeleteLeaveType");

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

        public bool ActivateDeactivate(AdminLeaveDTO adminLeaveDTO)//string VendorID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_AdminLeaveActDiact_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@LeaveType_ID", adminLeaveDTO.lblLeaveTypeID);
            parameter[1] = new SqlParameter("@IsActive", adminLeaveDTO.status);
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
                if (RowsAffected > 0)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

    }
}
