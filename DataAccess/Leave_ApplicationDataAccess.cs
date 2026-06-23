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
    public class Leave_ApplicationDataAccess : ILeave_ApplicationDataAccess
    {
        public DataSet FillDropDownList()
        {
            try
            {
                DataSet dsDetails = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
                dsDetails = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, strQuery);
                return dsDetails;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public bool InsLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            //DataSet result = new DataSet();
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] parameter = new SqlParameter[20];
            parameter[0] = new SqlParameter("@txtName", leave_ApplicationDTO.txtName);
            parameter[1] = new SqlParameter("@txtAppliedDate", leave_ApplicationDTO.txtAppliedDate);
            parameter[2] = new SqlParameter("@txtDesignation", leave_ApplicationDTO.txtDesignation);
            parameter[3] = new SqlParameter("@ddlStatus", leave_ApplicationDTO.ddlStatus);
            parameter[4] = new SqlParameter("@txtLeaveFrom", leave_ApplicationDTO.txtLeaveFrom);
            parameter[5] = new SqlParameter("@txtLeaveTo", leave_ApplicationDTO.txtLeaveTo);
            parameter[6] = new SqlParameter("@txtNoOfDays", leave_ApplicationDTO.txtNoOfDays);
            parameter[7] = new SqlParameter("@ddlDayType", leave_ApplicationDTO.ddlDayType);
            parameter[8] = new SqlParameter("@ddlHalfType", leave_ApplicationDTO.ddlHalfType);
            parameter[9] = new SqlParameter("@ddlLeaveTypes", leave_ApplicationDTO.ddlLeaveTypes);
            parameter[10] = new SqlParameter("@LeaveType_ID", leave_ApplicationDTO.ddlLeaveTypesID);
            parameter[11] = new SqlParameter("@txtComment", leave_ApplicationDTO.txtComment);
            parameter[12] = new SqlParameter("@LeaveDays", leave_ApplicationDTO.LeaveDays);
            parameter[13] = new SqlParameter("@UID", leave_ApplicationDTO.UID);
            parameter[14] = new SqlParameter("@ShortLeaveFromDate", leave_ApplicationDTO.ShortLeaveFromDate);
            parameter[15] = new SqlParameter("@ShortLeaveToDate", leave_ApplicationDTO.ShortLeaveToDate);
            parameter[16] = new SqlParameter("@ShortLeaveFromTime", leave_ApplicationDTO.ShortLeaveFromTime);
            parameter[17] = new SqlParameter("@ShortLeaveToTime", leave_ApplicationDTO.ShortLeaveToTime);
            parameter[18] = new SqlParameter("@StatusID", leave_ApplicationDTO.StatusID);
            parameter[19] = new SqlParameter("@Operation", "InsertLeaveApps");

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

        public DataSet ShowMyLeaveBalace(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@txtName", leave_ApplicationDTO.UserName);
            param[1] = new SqlParameter("@Operation", "FillGrid");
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

        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@Operation", "FillDropDown");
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

        public bool ActivateDeactivate(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            string sp_name = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@LeaveID", leave_ApplicationDTO.LeaveID);
            parameter[1] = new SqlParameter("@IsActive", leave_ApplicationDTO.Status);
            parameter[2] = new SqlParameter("@Operation", "Act_Deact");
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

        public DataSet CheckTotalCompOffBalance(string text,string selectedValue)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@UID", text);
            param[1] = new SqlParameter("@LeaveType", selectedValue);
            param[2] = new SqlParameter("@Operation", "TotalCompOffBalance");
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

        public bool UpdateLeaveApplication(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApplication_Web";

            SqlParameter[] parameter = new SqlParameter[16];

            parameter[0] = new SqlParameter("@LeaveID", leave_ApplicationDTO.LeaveID);
            parameter[1] = new SqlParameter("@txtName", leave_ApplicationDTO.txtName);
            parameter[2] = new SqlParameter("@txtAppliedDate", leave_ApplicationDTO.txtAppliedDate);
            parameter[3] = new SqlParameter("@txtDesignation", leave_ApplicationDTO.txtDesignation);
            parameter[4] = new SqlParameter("@ddlStatus", leave_ApplicationDTO.ddlStatus);
            parameter[5] = new SqlParameter("@txtLeaveFrom", leave_ApplicationDTO.txtLeaveFrom);
            parameter[6] = new SqlParameter("@txtLeaveTo", leave_ApplicationDTO.txtLeaveTo);
            parameter[7] = new SqlParameter("@ddlDayType", leave_ApplicationDTO.ddlDayType);

            parameter[8] = new SqlParameter("@ddlHalfType", leave_ApplicationDTO.ddlHalfType);
            parameter[9] = new SqlParameter("@ddlLeaveTypes", leave_ApplicationDTO.ddlLeaveTypes);
            parameter[10] = new SqlParameter("@txtNoOfDays", leave_ApplicationDTO.txtNoOfDays);
            parameter[11] = new SqlParameter("@txtComment", leave_ApplicationDTO.txtComment);
            parameter[12] = new SqlParameter("@LeaveType_ID", leave_ApplicationDTO.ddlLeaveTypesID);
            parameter[13] = new SqlParameter("@LeaveDays", leave_ApplicationDTO.LeaveDays);
            parameter[15] = new SqlParameter("@IsActive", leave_ApplicationDTO.ddlDayType);

            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);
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

        public DataSet CheckData(Leave_ApplicationDTO leave_ApplicationDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@CLeaveFrom", leave_ApplicationDTO.txtLeaveFrom);
            param[1] = new SqlParameter("@CLeaveTo", leave_ApplicationDTO.txtLeaveTo);
            param[2] = new SqlParameter("@Name", leave_ApplicationDTO.UserName);
            param[3] = new SqlParameter("@Operation", "CheckRecord");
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

        public DataSet FillDayFormat(string DayFormat)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Dayformat", DayFormat);
            param[1] = new SqlParameter("@Operation", "CheckDayformat");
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

        public DataSet CheckBalance(string UID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApplication_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UID", UID);
            param[1] = new SqlParameter("@Operation", "CheckBalance");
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
    }
}
