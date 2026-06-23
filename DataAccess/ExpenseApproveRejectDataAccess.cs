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
  public  class ExpenseApproveRejectDataAccess : IExpenseApproveRejectDataAccess
    {

        public DataSet FillDataInGrid( string ManagerID)
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[2];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInGridExpenseApproveReject");
            sp_para[1] = new SqlParameter("@ManagerID", ManagerID);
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
        public bool UpdateManagerStatus(ExpenseApproveRejectDTO expenseApproveRejectDTO)//string ReportID, string MngrStatus, string ManagerComment
        {
            bool result = false;
            int RowsAffected = 0;
            string sp_name = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@ReportID", expenseApproveRejectDTO.ReportID);
            parameter[1] = new SqlParameter("@MngrStatus", expenseApproveRejectDTO.MngrStatus);
            parameter[2] = new SqlParameter("@ManagerComment", expenseApproveRejectDTO.ManagerComment);
            parameter[3] = new SqlParameter("@Operation", "UpdateManagerStatus");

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

        public static DataSet Expenseapprovegrid()
        {
            DataSet DatasetName = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] sp_para = new SqlParameter[1];
            sp_para[0] = new SqlParameter("@Operation", "FillDataInGridExpenseApprove");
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
    }
}
