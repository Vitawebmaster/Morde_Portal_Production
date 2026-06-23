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
   public class AssignLeaveDataAccess : IAssignLeaveDataAccess
    {

        public DataSet FillDataInDropDown()
        {
            try
            {
                DataSet DatasetName = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_AssignLeave_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@Operation", "FillDropDownForAssignLeave");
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
            catch (Exception)
            {

                throw;
            }
        }

        public bool InsertAssignLeave(AssignLeaveDTO assignLeaveDTO)//string Name, string AddLeaveForYear, string LeaveType, string LeaveTypeId, string LeaveDays1
        {
            //Read_Data();

            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_AssignLeave_Web";
            SqlParameter[] parameter = new SqlParameter[7];
            parameter[0] = new SqlParameter("@Name", assignLeaveDTO.Name);
            parameter[1] = new SqlParameter("@UserID", assignLeaveDTO.UserID);
            //parameter[2] = new SqlParameter("@CL", assignLeaveDTO.CL);
            //parameter[3] = new SqlParameter("@SL", assignLeaveDTO.SL);
            //parameter[4] = new SqlParameter("@PL", assignLeaveDTO.PL);
            parameter[2] = new SqlParameter("@LeaveType", assignLeaveDTO.LeaveType);
            parameter[3] = new SqlParameter("@LeaveTypeId", assignLeaveDTO.LeaveTypeId);
            parameter[4] = new SqlParameter("@EligibleDay", assignLeaveDTO.LeaveDays1);
            parameter[5] = new SqlParameter("@LeaveForYear", assignLeaveDTO.LeaveForYear);
            parameter[6] = new SqlParameter("@Operation", "InsertAssignLeave");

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


        public DataSet SearchData(AssignLeaveDTO assignLeaveDTO)//string LeaveType, string AddLeaveForYear, string Name
        {
            try
            {
                DataSet DatasetName = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_AssignLeave_Web";
                SqlParameter[] sp_para = new SqlParameter[4];
                sp_para[0] = new SqlParameter("@Ltype", assignLeaveDTO.LeaveType);
                sp_para[1] = new SqlParameter("@ALFY", assignLeaveDTO.LeaveForYear);
                sp_para[2] = new SqlParameter("@UserID", assignLeaveDTO.UserID);
                sp_para[3] = new SqlParameter("@Operation", "ReadData");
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
            catch (Exception)
            {

                throw;
            }
        }


        public DataSet FillDataInGrid()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_AssignLeave_Web";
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

        public bool ActivateDeactivate(AssignLeaveDTO assignLeaveDTO)//string VendorID, bool status
        {
            string sp_name = "proc_CEMSRevamp_DML_AdminAssignLeaveActDiact_Web";
            bool result = false;
            int RowsAffected = 0;
            SqlParameter[] parameter = new SqlParameter[2];
            parameter[0] = new SqlParameter("@UserID", assignLeaveDTO.UserID);
            parameter[1] = new SqlParameter("@IsActive", assignLeaveDTO.status);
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

        
        public DataSet getDropDownID(AssignLeaveDTO assignLeaveDTO)
        {
            try
            {
                DataSet DatasetName = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_AssignLeave_Web";
                SqlParameter[] sp_para = new SqlParameter[2];
                sp_para[0] = new SqlParameter("@LeaveTypeID", assignLeaveDTO.LeaveTypeId);
                sp_para[1] = new SqlParameter("@Operation", "EligibleLeave");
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
            catch (Exception)
            {

                throw;
            }
        }
    }
}
