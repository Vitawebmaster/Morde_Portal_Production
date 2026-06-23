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
    public class Leave_ApprovalDataAccess : ILeave_ApprovalDataAccess
    {
        public DataSet FillDatainGrid(string UserId)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param = new SqlParameter[2];

            param[0] = new SqlParameter("@Operation", "FillGrid");
            param[1] = new SqlParameter("@UserId", UserId);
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
            string strQuery = "proc_CEMSRevamp_DML_LeaveApproval_Web";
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

        public DataSet ApproveMAnager(string Uid)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@UserId", Uid);
            sp_para[1] = new SqlParameter("@Operation", "LeaveManagerApprove");

            try
            {
                DatasetName = DBConnection.ExecuteDataSetSPDB(strQuery, sp_para);
            }
            catch (Exception)
            {
                throw;
            }
            return DatasetName;

        }

        public DataSet FillDatainGridCompOffApproval(string userId)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserId", userId);
            param[1] = new SqlParameter("@Operation", "CopmOffApproval");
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

        public DataSet FillDataInControls(string LeaveID)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@LeaveID", LeaveID);
            param[1] = new SqlParameter("@Operation", "FillData");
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

        public bool UpdateManagerStatus(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param = new SqlParameter[5];
            param[0] = new SqlParameter("@LeaveID", leave_ApprovalDTO.LeaveID);
            param[1] = new SqlParameter("@MngrStatus", leave_ApprovalDTO.MngrStatus);
            param[2] = new SqlParameter("@MngrStatusID", leave_ApprovalDTO.LeaveStatusID);
            param[3] = new SqlParameter("@ManagerComment", leave_ApprovalDTO.ManagerComment);
            param[4] = new SqlParameter("@Operation", "UpdateStatusOfLeave");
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

        public bool UpdateLeaveCount(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param1 = new SqlParameter[4];
            param1[0] = new SqlParameter("@Leave_ID", leave_ApprovalDTO.LeaveID);
            param1[1] = new SqlParameter("@UserId", leave_ApprovalDTO.UserId);
            param1[2] = new SqlParameter("@LeaveTypeID", leave_ApprovalDTO.LeaveType_ID);
            param1[3] = new SqlParameter("@Operation", "UpdateLeaveCount");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param1);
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

        public bool CancelLeave(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param1 = new SqlParameter[4];
            param1[0] = new SqlParameter("@Leave_ID", leave_ApprovalDTO.LeaveID);
            param1[1] = new SqlParameter("@UserId", leave_ApprovalDTO.UserId);
            param1[2] = new SqlParameter("@LeaveTypeID", leave_ApprovalDTO.LeaveType_ID);
            param1[3] = new SqlParameter("@Operation", "CancelLeave");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param1);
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

        public bool UpdateCompOff(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param1 = new SqlParameter[5];
            param1[0] = new SqlParameter("@CompOffID", leave_ApprovalDTO.CompOffID);
            param1[1] = new SqlParameter("@NoOfDays", leave_ApprovalDTO.NoOfDays);
            param1[2] = new SqlParameter("@UserId", leave_ApprovalDTO.UserId);
            param1[3] = new SqlParameter("@Status", leave_ApprovalDTO.Status);
            param1[4] = new SqlParameter("@Operation", "UpdateCompOff");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param1);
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

        public DataSet GetCompOffNoOfdays(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@UserId", leave_ApprovalDTO.UserId);
            param[1] = new SqlParameter("@Operation", "GetCompOffNoOfdays");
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

        public bool RejectCompOff(Leave_ApprovalDTO leave_ApprovalDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_LeaveApproval_Web";
            SqlParameter[] param1 = new SqlParameter[5];
            param1[0] = new SqlParameter("@CompOffID", leave_ApprovalDTO.CompOffID);
            param1[1] = new SqlParameter("@Status", leave_ApprovalDTO.Status);
            param1[2] = new SqlParameter("@Operation", "RejectCompOff");
            try
            {
                RowsAffected = SqlHelper.ExecuteNonQuery(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, param1);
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
