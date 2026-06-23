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
   public class AdvanseRequestApproveRejectDataAccess : IAdvanseRequestApproveRejectDataAccess
    {
        public DataSet FillDataInDropDown()
        {
            try
            {
                DataSet DatasetName = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@Operation", "FillDropDownForAdvanceRequest");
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

        public DataSet FillDataInControls()
        {
            try
            {
                DataSet DatasetName = new DataSet();
                string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
                SqlParameter[] sp_para = new SqlParameter[1];
                sp_para[0] = new SqlParameter("@Operation", "FillDataInControls");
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


        public DataSet FillDataInGrid(String UID)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@Operation", "FillGridAdvanseRequestApproveReject");
            sp_para[1] = new SqlParameter("@UserId", UID);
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


        public DataSet ApproveManagerGrid(String UID)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            
            sp_para[0] = new SqlParameter("@Operation", "FillGridAdvanseRequestApprove");
            sp_para[1] = new SqlParameter("@UserId", UID);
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

        public bool UpdateManagerStatus(AdvanseRequestApproveRejectDTO advanseRequestApproveRejectDTO)//string AdvReqId, string MngrStatusText, string ManagerComment, string MngrStatusID
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] parameter = new SqlParameter[5];
            parameter[0] = new SqlParameter("@AdvReqId1", advanseRequestApproveRejectDTO.AdvReqId);
            parameter[1] = new SqlParameter("@MngrStatusText", advanseRequestApproveRejectDTO.MngrStatusText);
            parameter[2] = new SqlParameter("@ManagerComment1", advanseRequestApproveRejectDTO.ManagerComment);
            parameter[3] = new SqlParameter("@MngrStatusID", advanseRequestApproveRejectDTO.MngrStatusID);
            parameter[4] = new SqlParameter("@Operation", "UpdateManagerStatus1");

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
    }
}
