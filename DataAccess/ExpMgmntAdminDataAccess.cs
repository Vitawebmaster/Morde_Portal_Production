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
    public class ExpMgmntAdminDataAccess : IExpMgmntAdminDataAccess
    {
        
        public DataSet FillDD()
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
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

        public DataSet CheckRecords(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            DataSet ds1 = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param1 = new SqlParameter[3];
            param1[0] = new SqlParameter("@ReadExpenseType", expMgmntAdminDTO.ExpenseType);
            param1[1] = new SqlParameter("@ReadExpenseDetails", expMgmntAdminDTO.ExpenseDetails);
            param1[2] = new SqlParameter("@Operation", "CheckRecord");
            try
            {
                ds1 = DBConnection.ExecuteDataSetSPDB(strQuery, param1);
            }
            catch (Exception)
            {
                throw;
            }
            return ds1;
        }

        public DataSet FillDataInControls(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            DataSet ds = new DataSet();
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@ExpenseID", expMgmntAdminDTO.EID);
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

        public bool UpdateExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[4];
            param[0] = new SqlParameter("@Expense_ID", expMgmntAdminDTO.EID);
            param[1] = new SqlParameter("@PopUptxtExpenseType", expMgmntAdminDTO.ExpenseType);
            param[2] = new SqlParameter("@PopUpExpenseDetails", expMgmntAdminDTO.ExpenseDetails);
            param[3] = new SqlParameter("@Operation", "Update");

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

        public bool DeleteExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[2];
            param[0] = new SqlParameter("@Expense_ID", expMgmntAdminDTO.EID);
            param[1] = new SqlParameter("@Operation", "Delete");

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

        public bool AddExpMgmnt(ExpMgmntAdminDTO expMgmntAdminDTO)
        {
            bool result = false;
            int RowsAffected = 0;
            string strQuery = "proc_CEMSRevamp_DML_ExpenseManagement_Web";
            SqlParameter[] param = new SqlParameter[3];
            param[0] = new SqlParameter("@ExpenseType", expMgmntAdminDTO.ExpenseType);
            param[1] = new SqlParameter("@ExpenseDetails", expMgmntAdminDTO.ExpenseDetails);
            param[2] = new SqlParameter("@Operation", "AddExpDetails");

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


    }

}
