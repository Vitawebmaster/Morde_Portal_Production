using CEMS.DTO;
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
    public class AccountStatemenetBillDataAccess
    {
        public DataSet FillAccountStatement(AccountStatementBillDTO accountstatementBillDTO)
        {
      
            DataSet ds = new DataSet();
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@CustomerName", accountstatementBillDTO.CustomerName);
            parameter[1] = new SqlParameter("@FromDate", accountstatementBillDTO.FromDate);
            parameter[2] = new SqlParameter("@ToDate", accountstatementBillDTO.Todate);
            parameter[3] = new SqlParameter("@DealerID", accountstatementBillDTO.DealerID);

            string sp_name = "Proc_MFPL_AccountStateSummry";
            try
            {
                //  ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);
                ds = SqlHelper.ExecuteDataset(SqlHelper.ConnectionString(), CommandType.StoredProcedure, sp_name, parameter);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        public DataSet FillAccountStatementDetails(AccountStatementBillDTO accountstatementBillDTO)
        {
            string sp_name = "Proc_MFPL_AccountStateMentDetail";
            DataSet ds = new DataSet();
            SqlParameter[] parameter = new SqlParameter[4];
            parameter[0] = new SqlParameter("@CustomerName", accountstatementBillDTO.CustomerName);
            parameter[1] = new SqlParameter("@FromDate", accountstatementBillDTO.FromDate);
            parameter[2] = new SqlParameter("@ToDate", accountstatementBillDTO.Todate);
            parameter[3] = new SqlParameter("@DealerID", accountstatementBillDTO.DealerID);
            try
            {
                ds = DBConnection.ExecuteDataSetSPDB(sp_name, parameter);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }
    }
}
